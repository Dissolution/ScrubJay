namespace ScrubJay.Collections;

[PublicAPI]
public readonly struct TupleEnumerable<T> : IEnumerable<object?>, IEnumerable
    where T : ITuple
{
    private readonly T _tuple;

    public TupleEnumerable(T tuple)
    {
        _tuple = tuple;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    IEnumerator<object?> IEnumerable<object?>.GetEnumerator() => GetEnumerator();

    public TupleEnumerator<T> GetEnumerator() => new TupleEnumerator<T>(_tuple);
}

[PublicAPI]
[MustDisposeResource(false)]
public struct TupleEnumerator<T> : IEnumerator<object?>, IEnumerator, IDisposable
    where T : ITuple
{
    private readonly T _tuple;
    private int _index;

    public readonly object? Current
    {
        get
        {
            if (_index < 0)
                throw Ex.Enumeration.NotStarted();
            if (_index >= _tuple.Length)
                throw Ex.Enumeration.Finished();
            return _tuple[_index];
        }
    }

    public TupleEnumerator(T tuple)
    {
        _tuple = tuple;
        _index = -1;
    }

    public bool MoveNext()
    {
        int nextIndex = _index + 1;
        if ((uint)nextIndex < (uint)_tuple.Length)
        {
            _index = nextIndex;
            return true;
        }

        return false;
    }

    public void Reset()
    {
        _index = -1;
    }

    readonly void IDisposable.Dispose()
    {
        // do nothing
    }
}