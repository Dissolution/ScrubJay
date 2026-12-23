using ScrubJay.Generics;

namespace ScrubJay.Functional;

[PublicAPI]
public static class Ref
{
    public static Ref<T> Create<T>(Span<T> span, Index index)
    {
        if (index.TryGetOffset(span.Length, out var offset))
        {
            return new Ref<T>(ref span[offset]);
        }
        throw new ArgumentException();
    }
    
    public static Ref<T> Create<T>(T[] array, Index index)
    {
        if (index.TryGetOffset(array.Length, out var offset))
        {
            return new Ref<T>(ref array[offset]);
        }
        throw new ArgumentException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ref<T> Create<T>(ref T value) => new(ref value);
}


