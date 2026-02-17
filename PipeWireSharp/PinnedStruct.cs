namespace PipeWireSharp;

internal readonly struct PinnedStruct<T> where T : struct
{
    private readonly T[] buffer = GC.AllocateArray<T>(1, true);

    public PinnedStruct()
    {
    }
    public PinnedStruct(T initialValue) => this.Value = initialValue;

    public ref T Value => ref this.buffer[0];
}
