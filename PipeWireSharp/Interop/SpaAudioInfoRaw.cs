using System.Runtime.InteropServices;

namespace PipeWireSharp.Interop;

[StructLayout(LayoutKind.Sequential)]
internal struct SpaAudioInfoRaw
{
	public SpaAudioFormat format;
	public uint flags;
	public uint rate;
	public uint channels;
	public unsafe fixed uint position[64];
};
