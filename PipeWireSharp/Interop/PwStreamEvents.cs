using System.Runtime.InteropServices;

namespace PipeWireSharp.Interop;

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct PwStreamEvents
{
	public uint version;
	public delegate* unmanaged[Cdecl]<nint, void> destroy;
	public delegate* unmanaged[Cdecl]<nint, PwStreamState, PwStreamState, nint, void> state_changed;
	public delegate* unmanaged[Cdecl]<nint, uint, nint, void> control_info;
	public delegate* unmanaged[Cdecl]<nint, uint, nint, uint, void> io_changed;
	public delegate* unmanaged[Cdecl]<nint, uint, nint, void> param_changed;
	public delegate* unmanaged[Cdecl]<nint, nint, void> add_buffer;
	public delegate* unmanaged[Cdecl]<nint, nint, void> remove_buffer;
	public delegate* unmanaged[Cdecl]<nint, void> process;
	public delegate* unmanaged[Cdecl]<nint, void> drained;
	public delegate* unmanaged[Cdecl]<nint, nint, void> command;
	public delegate* unmanaged[Cdecl]<nint, void> trigger_done;
}
