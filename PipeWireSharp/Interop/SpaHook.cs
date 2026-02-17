using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace PipeWireSharp.Interop;

[StructLayout(LayoutKind.Sequential)]
internal struct SpaHook
{
	public SpaList link;
	public SpaCallbacks cb;

	public unsafe delegate* unmanaged[Cdecl]<SpaHook*, void> removed;
	public nint priv;

    public readonly bool IsInitialized => this.link.prev != 0;

	public static void Remove(ref SpaHook hook)
	{
		unsafe
		{
			Remove((SpaHook*)Unsafe.AsPointer(ref hook));
		}
	}
    public static unsafe void Remove(SpaHook* hook)
	{
		unsafe
		{
			if (hook->IsInitialized)
				SpaList.Remove(&hook->link);

			if (hook->removed != null)
				hook->removed(hook);
		}
	}
}
