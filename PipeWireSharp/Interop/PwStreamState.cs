namespace PipeWireSharp.Interop;

/// <summary>
/// Represents a PipeWire stream state.
/// </summary>
public enum PwStreamState
{
	/// <summary>
	/// The stream is in an error state.
	/// </summary>
	Error = -1,
	/// <summary>
	/// The stream is not connected.
	/// </summary>
	Unconnected = 0,
	/// <summary>
	/// The stream is connecting.
	/// </summary>
	Connecting = 1,
	/// <summary>
	/// The stream is paused.
	/// </summary>
	Paused = 2,
	/// <summary>
	/// The stream is playing.
	/// </summary>
	Streaming = 3
};
