using System.Runtime.InteropServices;

namespace PipeWireSharp.Interop;

[StructLayout(LayoutKind.Sequential)]
internal struct SpaBuffer
{
	public uint n_metas;
	public uint n_datas;
	public unsafe SpaMeta* metas;
	public unsafe SpaData* datas;
};
