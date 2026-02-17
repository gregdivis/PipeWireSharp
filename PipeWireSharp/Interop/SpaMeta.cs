using System.Runtime.InteropServices;

namespace PipeWireSharp.Interop;

[StructLayout(LayoutKind.Sequential)]
internal struct SpaMeta
{
	public uint type;
	public uint size;
	public unsafe void* data;
};
