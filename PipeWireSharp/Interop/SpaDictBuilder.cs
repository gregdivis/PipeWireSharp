using System.Runtime.InteropServices;
using System.Text;

namespace PipeWireSharp.Interop;

internal sealed class SpaDictBuilder : IDisposable
{
	private readonly SpaDictItem[] items;
	private readonly List<GCHandle> handles;

	public SpaDictBuilder(IReadOnlyDictionary<string, string> values)
	{
		this.items = new SpaDictItem[values.Count];

		var handles = new List<GCHandle>();
		try
		{
			int i = 0;
			foreach (var item in values)
			{
				// make sure we have a null at the end
				var keyBytes = new byte[Encoding.UTF8.GetByteCount(item.Key) + 1];
				Encoding.UTF8.GetBytes(item.Key, keyBytes);

				// make sure we have a null at the end
				var valueBytes = new byte[Encoding.UTF8.GetByteCount(item.Value) + 1];
				Encoding.UTF8.GetBytes(item.Value, valueBytes);

				handles.Add(GCHandle.Alloc(keyBytes, GCHandleType.Pinned));
				this.items[i].key = Marshal.UnsafeAddrOfPinnedArrayElement(keyBytes, 0);

				handles.Add(GCHandle.Alloc(valueBytes, GCHandleType.Pinned));
				this.items[i++].value = Marshal.UnsafeAddrOfPinnedArrayElement(valueBytes, 0);
			}

			handles.Add(GCHandle.Alloc(this.items, GCHandleType.Pinned));
			this.handles = handles;
		}
		catch
		{
			foreach (var handle in handles)
				handle.Free();

			throw;
		}
	}

	public SpaDict GetSpaDict()
	{
		unsafe
		{
			return new SpaDict
			{
				flags = 0,
				n_items = (uint)this.items.Length,
				items = (SpaDictItem*)Marshal.UnsafeAddrOfPinnedArrayElement(this.items, 0)
			};
		}
	}

	public void Dispose()
	{
		foreach (var handle in this.handles)
			handle.Free();

		this.handles.Clear();
	}
}
