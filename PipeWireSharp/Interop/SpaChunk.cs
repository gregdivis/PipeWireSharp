using System.Runtime.InteropServices;

namespace PipeWireSharp.Interop;

[StructLayout(LayoutKind.Sequential)]
internal struct SpaChunk
{
	public uint offset;
	public uint size;
	public int stride;
	public int flags;
};
