using System.Runtime.InteropServices;

namespace PipeWireSharp.Interop;

[StructLayout(LayoutKind.Sequential)]
internal struct SpaList
{
	public nint next;
	public nint prev;

	public static unsafe void Remove(SpaList* elem)
	{
		((SpaList*)elem->prev)->next = elem->next;
		((SpaList*)elem->next)->prev = elem->prev;
	}
}
