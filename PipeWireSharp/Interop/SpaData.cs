using System.Runtime.InteropServices;

namespace PipeWireSharp.Interop;

[StructLayout(LayoutKind.Sequential)]
internal struct SpaData
{
	public uint type;
	public uint flags;
	public long fd;
	public uint mapoffset;
	public uint maxsize;
	public unsafe void* data;
	public unsafe SpaChunk* chunk;
};
