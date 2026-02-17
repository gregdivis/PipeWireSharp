using System.Runtime.InteropServices;

namespace PipeWireSharp.Interop;

[StructLayout(LayoutKind.Sequential)]
internal struct PwBuffer
{
	public unsafe SpaBuffer* buffer;
	public nint user_data;
	public ulong size;
	public ulong requested;
	public ulong time;
}
