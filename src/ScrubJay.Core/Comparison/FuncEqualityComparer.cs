namespace ScrubJay.Comparison;

[PublicAPI]
public sealed class FuncEqualityComparer<T> : IEqualityComparer<T>, IEqualityComparer
#if NET9_0_OR_GREATER
    where T : allows ref struct
#endif
{
    private readonly Func<T?, T?, bool> _equals;
    private readonly Func<T, int> _getHashCode;

    public FuncEqualityComparer(Func<T?, T?, bool> equals, Func<T, int> getHashCode)
    {
        _equals = equals;
        _getHashCode = getHashCode;
    }

    bool IEqualityComparer.Equals(object? objLeft, object? objRight)
    {
        if (objLeft is T left && objRight is T right)
            return _equals(left, right);
        return false;
    }

    int IEqualityComparer.GetHashCode(object obj)
    {
        if (obj is T value)
            return _getHashCode(value);
        return HashCode.NullHash;
    }

    public bool Equals(T? left, T? right) => _equals(left, right);

    public int GetHashCode([DisallowNull] T value) => _getHashCode(value);
}