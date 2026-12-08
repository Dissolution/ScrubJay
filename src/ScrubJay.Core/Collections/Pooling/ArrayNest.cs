using System.Buffers;

namespace ScrubJay.Collections.Pooling;

[PublicAPI]
public abstract class ArrayNest<T> : Nest<T[]>
{
    public static BufferedArrayNest<T> Shared { get; } = new BufferedArrayNest<T>(System.Buffers.ArrayPool<T>.Shared);

    public abstract T[] Rent(int minLength);

#pragma warning disable CA1716
    public abstract void Return(T[]? array, bool clear);
#pragma warning restore CA1716
}