using System.Runtime.InteropServices;

namespace PipeWireSharp.Interop;

internal static partial class LibPipewire
{
	public const string LibraryName = "libpipewire-0.3.so";

	public const uint PW_ID_ANY = uint.MaxValue;

	[LibraryImport(LibraryName)]
	public static partial void pw_init(nint argc, nint argv);
	[LibraryImport(LibraryName)]
	public static partial nint pw_main_loop_new(nint props);
	[LibraryImport(LibraryName)]
	public static partial nint pw_main_loop_get_loop(nint loop);
	[LibraryImport(LibraryName)]
	public static partial void pw_main_loop_run(nint loop);

	[LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
	public static partial nint pw_thread_loop_new(string name, nint props);

	[LibraryImport(LibraryName)]
	public static partial int pw_thread_loop_start(nint loop);
	[LibraryImport(LibraryName)]
	public static partial void pw_thread_loop_stop(nint loop);

	[LibraryImport(LibraryName)]
	public static partial nint pw_thread_loop_get_loop(nint loop);
	[LibraryImport(LibraryName)]
	public static partial void pw_thread_loop_destroy(nint loop);

	[LibraryImport(LibraryName)]
	public static partial void pw_thread_loop_lock(nint loop);
	[LibraryImport(LibraryName)]
	public static partial void pw_thread_loop_unlock(nint loop);

	[LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
	public static partial nint pw_stream_new_simple(nint loop, string name, IntPtr props, ref readonly PwStreamEvents events, nint user_data);

	[LibraryImport(LibraryName)]
	public static partial int pw_stream_set_active(nint stream, [MarshalAs(UnmanagedType.I1)] bool active);

	[LibraryImport(LibraryName)]
	public static partial nint pw_context_new(nint main_loop, nint props, uint user_data_size);

	[LibraryImport(LibraryName)]
	public static partial nint pw_context_connect(nint context, nint properties, uint user_data_size);

	[LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
	public static partial nint pw_stream_new(nint core, string name, nint props);

	[LibraryImport(LibraryName)]
	public static partial void pw_stream_add_listener(nint stream, out SpaHook listener, ref readonly PwStreamEvents events, nint data);

	[LibraryImport(LibraryName)]
	public static partial int pw_stream_connect(nint stream, SpaDirection direction, uint target_id, PwStreamFlags flags, ref readonly ReadOnlySpan<byte> @params, uint n_params);

	[LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
	public static partial nint pw_properties_new_string(string obj);

	[LibraryImport(LibraryName)]
	public static partial void pw_properties_free(nint properties);

	[LibraryImport(LibraryName)]
	public static unsafe partial PwBuffer* pw_stream_dequeue_buffer(nint stream);

	[LibraryImport(LibraryName)]
	public static unsafe partial int pw_stream_queue_buffer(nint stream, PwBuffer* buffer);

	[LibraryImport(LibraryName)]
	public static partial int pw_stream_update_params(nint stream, ref readonly ReadOnlySpan<byte> @params, uint n_params);

	[LibraryImport(LibraryName)]
	public static partial void pw_context_destroy(nint context);

	[LibraryImport(LibraryName)]
	public static partial int pw_core_disconnect(nint core);

	[LibraryImport(LibraryName)]
	public static partial void pw_stream_destroy(nint stream);

	[LibraryImport(LibraryName)]
	public static partial nint pw_properties_new_dict(ref readonly SpaDict dict);
}
