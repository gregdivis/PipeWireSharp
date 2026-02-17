using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using static PipeWireSharp.Interop.LibPipewire;

[assembly: SupportedOSPlatform("linux")]

namespace PipeWireSharp;

/// <summary>
/// Contains static methods to configure and detect PipeWire.
/// </summary>
public static class PipeWire
{
    private static bool initialized;
    private static readonly Lazy<bool> available = new(GetIsAvailable);

    /// <summary>
    /// Gets a value indicating whether PipeWire is present on this system.
    /// </summary>
    public static bool IsAvailable => available.Value;

    /// <summary>
    /// Initializes PipeWire with optional arguments.
    /// </summary>
    /// <param name="args">Arguments to pass to PipeWire.</param>
    /// <remarks>
    /// This may be called manually to initialize PipeWire with specific arguments, but will be called
    /// automatically with no arguments if necessary.
    /// </remarks>
    public static void Initialize(params ReadOnlySpan<string> args)
    {
        if (Volatile.Read(ref initialized))
            return;

        if (args.Length == 0)
        {
            pw_init(0, 0);
        }
        else
        {
            var data = new byte[512];
            int dataLength = 0;
            Span<int> lengths = stackalloc int[args.Length];

            for (int i = 0; i < args.Length; i++)
                lengths[i] = alloc(args[i]);

            unsafe
            {
                fixed (byte* ptr = data)
                {
                    byte** argv = stackalloc byte*[args.Length];
                    argv[0] = ptr;
                    for (int i = 0; i < lengths.Length - 1; i++)
                        argv[i + 1] = ptr + lengths[i];
                    
                    pw_init(args.Length, (nint)argv);
                }
            }

            int alloc(string s)
            {
                int startOffset = dataLength;
                int written;
                while (!Encoding.UTF8.TryGetBytes(s, data[dataLength..], out written))
                {
                    Array.Resize(ref data, data.Length * 2);
                }

                dataLength += written;
                if (dataLength >= data.Length)
                    Array.Resize(ref data, data.Length * 2);

                data[dataLength++] = 0;

                return dataLength - startOffset;
            }
        }

        initialized = true;
    }

    private static bool GetIsAvailable()
    {
        if (Volatile.Read(ref initialized))
            return true;

        bool available = false;

        if (NativeLibrary.TryLoad(LibraryName, out var handle))
        {
            available = true;
            NativeLibrary.Free(handle);
        }

        return available;
    }
}
