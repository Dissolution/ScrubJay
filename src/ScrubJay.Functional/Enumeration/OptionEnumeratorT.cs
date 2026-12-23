namespace ScrubJay.Functional;

[PublicAPI]
[MustDisposeResource(false)]
public sealed class OptionEnumerator<T> :
    IEnumerable<T>, IEnumerable,
    IEnumerator<T>, IEnumerator, IDisposable
{
    private readonly bool _hasValue;
    private readonly T? _value;
    private bool _canYield;

    object? IEnumerator.Current => _value;
    public T Current => _value!;

    public OptionEnumerator()
    {
        _hasValue = false;
        _value = default!;
        _canYield = false;
    }

    public OptionEnumerator(T value)
    {
        _hasValue = true;
        _value = value;
        _canYield = true;
    }

    public bool MoveNext()
    {
        if (_canYield)
        {
            _canYield = false;
            return true;
        }
        return false;
    }

    public void Reset()
    {
        _canYield = _hasValue;
    }

    void IDisposable.Dispose()
    {
        // do nothing
    }

    IEnumerator IEnumerable.GetEnumerator() => this;

    IEnumerator<T> IEnumerable<T>.GetEnumerator() => this;

    public OptionEnumerator<T> GetEnumerator() => this;
}