namespace ScrubJay.Functional;

[Flags]
internal enum EnumeratorFlags : byte
{
    Empty = 0,
    CanYield = 1 << 0,
    HasValue = 1 << 1,
}

[PublicAPI]
[StructLayout(LayoutKind.Auto)]
public ref struct ArsOptionEnumerator<T>
    where T : allows ref struct
{
    private readonly T? _value;
    private EnumeratorFlags _flags;

    public readonly T Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _value!;
    }

    public readonly bool HasValue
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _flags >= EnumeratorFlags.HasValue;
    }

    public ArsOptionEnumerator(T value)
    {
        _value = value;
        _flags = EnumeratorFlags.HasValue | EnumeratorFlags.CanYield;
    }

    public bool MoveNext()
    {
        if ((_flags & EnumeratorFlags.CanYield) != 0)
        {
            _flags &= ~EnumeratorFlags.CanYield;
            return true;
        }

        return false;
    }

    public void Reset()
    {
        _flags = (EnumeratorFlags)((byte)_flags | ((byte)_flags >> 1));
    }

    public readonly ArsOptionEnumerator<T> GetEnumerator() => this;
}