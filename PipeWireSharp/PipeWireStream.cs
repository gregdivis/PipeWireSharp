using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using PipeWireSharp.Interop;
using static PipeWireSharp.Interop.LibPipewire;

namespace PipeWireSharp;

/// <summary>
/// Encapsulates a PipeWire playback stream.
/// </summary>
public sealed class PipeWireStream : IDisposable
{
    private readonly nint stream;
    private static readonly PinnedStruct<PwStreamEvents> pwEvents = new(new PwStreamEvents
    {
        version = 2,
        process = &NativeProcess,
        param_changed = &NativeParamChange,
        state_changed = &NativeStateChanged
    });
    private readonly PinnedStruct<SpaHook> hook = new();
    private readonly GCHandle handle;
    private readonly Func<Span<byte>, int> writeData;
    private readonly uint stride;
    private bool disposed;

    internal PipeWireStream(PipeWireContext context, nint stream, PipeWireStreamOptions options)
    {
        this.Context = context;
        this.stream = stream;
        this.writeData = options.WriteData;
        this.stride = FormatSize(options.Format) * (uint)options.Channels;
        this.handle = GCHandle.Alloc(this);
        pw_stream_add_listener(this.stream, out this.hook.Value, in pwEvents.Value, GCHandle.ToIntPtr(handle));

        Span<byte> buffer = stackalloc byte[512];
        WriteSpaBuffer(buffer, options.Format, options.Rate, options.Channels);
        var span = (ReadOnlySpan<byte>)buffer;

        try
        {
            int res = pw_stream_connect(
                this.stream,
                SpaDirection.Output,
                PW_ID_ANY,
                PwStreamFlags.AutoConnect | PwStreamFlags.MapBuffers | PwStreamFlags.Inactive | (options.RealTimeProcess ? PwStreamFlags.RT_Process : 0),
                in span,
                1
            );
            PipeWireException.ThrowIfNonZero(res, nameof(pw_stream_connect));
        }
        catch
        {
            using var threadLock = new PwThreadLock(context.ThreadLoop);
            SpaHook.Remove(ref this.hook.Value);
            pw_stream_destroy(this.stream);
            this.handle.Free();
            throw;
        }
    }

    /// <summary>
    /// Gets the <see cref="PipeWireContext"/> which owns this instance.
    /// </summary>
    public PipeWireContext Context { get; }
    /// <summary>
    /// Gets the current state of the stream.
    /// </summary>
    public PwStreamState State { get; private set; }

    /// <summary>
    /// Sets the active state of the stream.
    /// </summary>
    /// <param name="active">Value indicating whether the stream is active or paused.</param>
    public void SetActive(bool active)
    {
        ObjectDisposedException.ThrowIf(this.disposed, this);

        using var pwLock = new PwThreadLock(this.Context.ThreadLoop);
        PipeWireException.ThrowIfNonZero(pw_stream_set_active(this.stream, active), nameof(pw_stream_set_active));
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (!this.disposed)
        {
            this.Context.RemoveStream(this);

            using var threadLock = new PwThreadLock(this.Context.ThreadLoop);
            SpaHook.Remove(ref this.hook.Value);
            pw_stream_destroy(this.stream);
            this.handle.Free();
            this.disposed = true;
        }
    }

    private void OnProcess()
    {
        if (Volatile.Read(ref this.disposed))
            return;

        unsafe
        {
            var b = pw_stream_dequeue_buffer(this.stream);
            if (b == null)
                return;

            var buf = b->buffer;
            byte* dst;
            if ((dst = (byte*)buf->datas[0].data) == null)
                return;

            uint frames = buf->datas[0].maxsize / this.stride;
            if (b->requested != 0)
                frames = (uint)Math.Min(b->requested, frames);

            var span = new Span<byte>(dst, (int)(frames * this.stride));
            int bytesWritten = this.writeData(span);
            if (bytesWritten <= 0)
            {
                // buffer underrun
                span.Clear();
                bytesWritten = span.Length;
            }

            buf->datas[0].chunk->offset = 0;
            buf->datas[0].chunk->stride = (int)this.stride;
            buf->datas[0].chunk->size = (uint)bytesWritten;

            pw_stream_queue_buffer(this.stream, b);
        }
    }
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void NativeProcess(nint data) => ((PipeWireStream?)GCHandle.FromIntPtr(data).Target)?.OnProcess();

    private void OnParamChanged(uint id, nint param)
    {
        if (this.disposed)
            return;

         if (id != (uint)SpaParamType.Format || param == 0)
             return;
    }

    private void OnStateChanged(PwStreamState state)
    {
        this.State = state;
    }

    private static void WriteSpaBuffer(Span<byte> buffer, SpaAudioFormat format, int rate, int channels)
    {
        var writer = new PodWriter(buffer);
        writer.WriteStartObject(SpaType.Object_Format, SpaParamType.EnumFormat);
        writer.WriteProperty(1, 1); // SPA_FORMAT_mediaType, SPA_MEDIA_TYPE_audio
        writer.WriteProperty(2, 1); // SPA_FORMAT_mediaSubtype, SPA_MEDIA_SUBTYPE_raw
        writer.WriteProperty(65537, (uint)format); // SPA_FORMAT_AUDIO_format
        writer.WriteProperty(65539, (uint)rate, SpaType.Int); // SPA_FORMAT_AUDIO_rate
        writer.WriteProperty(65540, (uint)channels, SpaType.Int); // SPA_FORMAT_AUDIO_channels
        writer.WriteStartProperty(65541); // SPA_FORMAT_AUDIO_position
        writer.WriteArray([]);
        writer.WriteEndObject();
    }

    private static uint FormatSize(SpaAudioFormat format)
    {
        return format switch
        {
            SpaAudioFormat.S8 or SpaAudioFormat.U8 => 1,
            >= SpaAudioFormat.S16_LE and <= SpaAudioFormat.U16_BE => 2,
            >= SpaAudioFormat.U24_32_LE and <= SpaAudioFormat.F32_BE => 4,
            SpaAudioFormat.F64_LE or SpaAudioFormat.F64_BE => 8,
            _ => throw new NotSupportedException($"{format} is not currently supported.")
        };
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void NativeParamChange(nint data, uint id, nint param) => ((PipeWireStream?)GCHandle.FromIntPtr(data).Target)?.OnParamChanged(id, param);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void NativeStateChanged(nint data, PwStreamState old, PwStreamState state, nint error)
    {
        ((PipeWireStream?)GCHandle.FromIntPtr(data).Target)?.OnStateChanged(state);
    }
}
