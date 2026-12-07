using System.Buffers;

namespace ScrubJay.Collections.Pooling;

[PublicAPI]
public sealed class ArrayPoolNest<T> : ArrayNest<T>
{
    private static readonly bool _autoClear;
    private static readonly int _minArrayLength;
    private static readonly int _maxArrayLength;

    public static ArrayPoolNest<T> Default { get; } = new ArrayPoolNest<T>(ArrayPool<T>.Shared);

    static ArrayPoolNest()
    {
        if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
        {
            _autoClear = true;
            _minArrayLength = 16;
            _maxArrayLength = Array.MaxLength;
        }
        else if (typeof(T) == typeof(char))
        {
            _autoClear = true;
            _minArrayLength = 512;
            _maxArrayLength = string.MaxLength;
        }
        else
        {
            _autoClear = false;
            _minArrayLength = 64;
            _maxArrayLength = Array.MaxLength;
        }
    }

    private readonly ArrayPool<T> _arrayPool;

    public bool AutoClear { get; init; } = _autoClear;

    public int MinArrayLength
    {
        get => field;
        init => field = int.Clamp(value, 0, _maxArrayLength);
    } = _minArrayLength;

    public int MaxArrayLength
    {
        get => field;
        init => field = int.Clamp(value, 8, _maxArrayLength);
    } = _maxArrayLength;

    public ArrayPoolNest(ArrayPool<T> arrayPool)
    {
        _arrayPool = arrayPool.ThrowIfNull();
    }

    public override T[] Rent() => Rent(MinArrayLength);

    public override T[] Rent(int minLength) => ArrayPool<T>.Shared.Rent(int.Clamp(minLength, MinArrayLength, MaxArrayLength));

    public override void Return(T[]? array)
        => Return(array, AutoClear);

    public override void Return(T[]? array, bool clear)
    {
        if (array is null)
            return;
        if (array.Length < MinArrayLength || array.Length > MaxArrayLength)
        {
            if (clear)
            {
                Array.Clear(array);
            }
            return;
        }

        ArrayPool<T>.Shared.Return(array, clear);
    }
}