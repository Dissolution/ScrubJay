using System.Buffers;

namespace ScrubJay.Collections.Pooling;

[PublicAPI]
public abstract class ArrayNest<T> : Nest<T[]>
{
    public static ArrayPoolNest<T> Shared { get; } = new ArrayPoolNest<T>(ArrayPool<T>.Shared);

    public abstract T[] Rent(int minLength);
    public abstract void Return(T[]? array, bool clear);
}