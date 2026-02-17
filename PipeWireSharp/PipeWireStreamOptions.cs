namespace PipeWireSharp;

/// <summary>
/// Contains initialization options for a <see cref="PipeWireStream"/>.
/// </summary>
/// <param name="Name">Name of the stream.</param>
/// <param name="Format">Stream sample format.</param>
/// <param name="Rate">Stream sample rate.</param>
/// <param name="Channels">Number of channels.</param>
/// <param name="WriteData">Callback which will be invoked to provide output audio data.</param>
/// <param name="Properties">Optional stream properties. When not specified, the default is:
/// <c>media.type=Audio media.category=Playback media.role=Music</c>
/// </param>
/// <param name="RealTimeProcess">
/// When <see langword="true"/>, the RT_PROCESS flag is set and <paramref name="WriteData"/> will be invoked directly from the realtime
/// playback thread. This requires extra caution when handling this callback and you should only set this if you need the lowest possible
/// latency and know the limitations for executing realtime code.
/// </param>
public sealed record class PipeWireStreamOptions(
    string Name,
    SpaAudioFormat Format,
    int Rate,
    int Channels,
    Func<Span<byte>, int> WriteData,
    IReadOnlyDictionary<string, string>? Properties = null,
    bool RealTimeProcess = false
);
