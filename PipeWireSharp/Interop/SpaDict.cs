using System.Runtime.InteropServices;

namespace PipeWireSharp.Interop;

[StructLayout(LayoutKind.Sequential)]
internal struct SpaDict
{
	public uint flags;
	public uint n_items;
	public unsafe SpaDictItem* items;
}
