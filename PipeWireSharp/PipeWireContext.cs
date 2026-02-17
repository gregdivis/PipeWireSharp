using System.Collections.Immutable;
using PipeWireSharp.Interop;
using static PipeWireSharp.Interop.LibPipewire;

namespace PipeWireSharp;

/// <summary>
/// Represents a PipeWire playback context.
/// </summary>
/// <remarks>
/// This class encapsulates a thread loop, context, and core. Normally you only need one instance of this
/// class for your application.
/// </remarks>
public sealed class PipeWireContext : IDisposable
{
    private readonly nint threadLoop;
    private readonly nint context;
    private readonly nint core;
    private ImmutableList<PipeWireStream> streams = [];
    private bool disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="PipeWireContext"/> class.
    /// </summary>
    public PipeWireContext()
    {
        PipeWire.Initialize();

        this.threadLoop = pw_thread_loop_new("PwSharpLoop", 0);
        PipeWireException.ThrowIfZeroOrNegative(this.threadLoop, nameof(pw_thread_loop_new));

        try
        {
            this.context = pw_context_new(pw_thread_loop_get_loop(this.threadLoop), 0, 0);
            PipeWireException.ThrowIfZeroOrNegative(this.context, nameof(pw_context_new));

            try
            {
                this.core = pw_context_connect(this.context, 0, 0);
                PipeWireException.ThrowIfZeroOrNegative(this.core, nameof(pw_context_connect));

                try
                {
                    PipeWireException.ThrowIfNonZero(pw_thread_loop_start(this.threadLoop), nameof(pw_thread_loop_start));
                }
                catch
                {
                    pw_core_disconnect(this.core);
                    throw;
                }
            }
            catch
            {
                pw_context_destroy(this.context);
                throw;
            }
        }
        catch
        {
            pw_thread_loop_destroy(this.threadLoop);
            throw;
        }
    }

    internal nint ThreadLoop => this.threadLoop;

    /// <summary>
    /// Creates a new audio playback stream.
    /// </summary>
    /// <param name="options">Stream creation and connect options.</param>
    /// <returns>Audio playback stream.</returns>
    public PipeWireStream CreateStream(PipeWireStreamOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentException.ThrowIfNullOrEmpty(options.Name);
        ArgumentNullException.ThrowIfNull(options.WriteData);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.Rate);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.Channels);
        ObjectDisposedException.ThrowIf(this.disposed, this);

        var properties = GetProperties(
            options.Properties ?? new Dictionary<string, string>
            {
                ["media.type"] = "Audio",
                ["media.category"] = "Playback",
                ["media.role"] = "Music"
            }
        );

        using var threadLock = new PwThreadLock(this.threadLoop);

        var stream = pw_stream_new(this.core, options.Name, properties);
        try
        {
            PipeWireException.ThrowIfZeroOrNegative(stream, nameof(pw_stream_new));
        }
        catch
        {
            pw_properties_free(properties);
            throw;
        }

        var s = new PipeWireStream(this, stream, options);
        ImmutableInterlocked.Update(ref this.streams, static (c, s) => c.Add(s), s);
        return s;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (!this.disposed)
        {
            var streams = this.streams;
            foreach (var stream in streams)
                stream.Dispose();

            pw_core_disconnect(this.core);
            pw_context_destroy(this.context);
            pw_thread_loop_stop(this.threadLoop);
            pw_thread_loop_destroy(this.threadLoop);
            this.disposed = true;
        }
    }

    internal void RemoveStream(PipeWireStream stream)
    {
        ImmutableInterlocked.Update(ref this.streams, static (c, s) => c.Remove(s), stream);
    }

    private static nint GetProperties(IReadOnlyDictionary<string, string> items)
    {
        using var dictBuilder = new SpaDictBuilder(items);
        var spaDict = dictBuilder.GetSpaDict();
        return pw_properties_new_dict(in spaDict);
    }
}
