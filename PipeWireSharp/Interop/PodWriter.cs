using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace PipeWireSharp.Interop;

internal ref struct PodWriter(Span<byte> buffer)
{
    private readonly Span<byte> data = buffer;
    private int offset;
    private InlineArray8<int> miniStack;
    private int stackPos;

    public readonly ReadOnlySpan<byte> Value => this.data[..this.offset];

    public void WriteStartObject(SpaType type, SpaParamType id)
    {
        this.Push(this.offset);
        Unsafe.WriteUnaligned(ref data[this.offset + 4], SpaType.Object);
        this.offset += 8;

        Unsafe.WriteUnaligned(ref data[this.offset], type);
        this.offset += 4;
        Unsafe.WriteUnaligned(ref data[this.offset], id);
        this.offset += 4;
    }

    public void WriteStartProperty(uint propertyType, uint flags = 0)
    {
        Unsafe.WriteUnaligned(ref data[this.offset], propertyType);
        Unsafe.WriteUnaligned(ref data[this.offset + 4], flags);
        this.offset += 8;
    }

    public void WriteArray(ReadOnlySpan<int> values, SpaType itemType = SpaType.Id)
    {
        int size = values.Length * 4 + 16;
        Unsafe.WriteUnaligned(ref data[this.offset], size);
        Unsafe.WriteUnaligned(ref data[this.offset + 4], SpaType.Array);
        Unsafe.WriteUnaligned(ref data[this.offset + 8], 4); // child_size
        Unsafe.WriteUnaligned(ref data[this.offset + 12], itemType); // child_type
        this.offset += 16;
        MemoryMarshal.AsBytes(values).CopyTo(this.data[this.offset..]);
        this.offset += values.Length * 4;
        this.Pad();
    }

    public void WriteProperty<TProperty, TValue>(TProperty property, TValue value)
        where TProperty : struct, Enum
        where TValue : struct, Enum
    {
        this.WriteProperty(Unsafe.BitCast<TProperty, uint>(property), Unsafe.BitCast<TValue, uint>(value), SpaType.Id);
    }

    public void WriteProperty(uint propertyType, uint value, SpaType valueType = SpaType.Id, uint flags = 0)
    {
        this.WriteStartProperty(propertyType, flags);
        Unsafe.WriteUnaligned(ref data[this.offset], 4);
        Unsafe.WriteUnaligned(ref data[this.offset + 4], valueType);
        Unsafe.WriteUnaligned(ref data[this.offset + 8], value);
        this.offset += 12;
        this.Pad();
    }

    public void WriteEndObject()
    {
        int length = this.offset - this.miniStack[this.stackPos];
        Unsafe.WriteUnaligned(ref data[this.miniStack[this.stackPos]], length);
        this.stackPos--;
    }

    private void Push(int value)
    {
        this.miniStack[this.stackPos++] = value;
    }
    private void Pad()
    {
        int remainder = this.offset % 8;
        if (remainder != 0)
            this.offset += 8 - remainder;
    }
}
