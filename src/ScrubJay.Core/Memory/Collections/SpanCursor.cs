namespace ScrubJay.Memory.Collections;

// IEnumerator<T> sits 'on' an element
// ICursor<T> sits 'between' elements

public interface IForwardCursor<T>
    where T : allows ref struct
{
    bool AtEnd { get; }
    RefOption<T> TryPeekNext();
    RefOption<T> TryNext();
}

public interface IEditableForwardCursor<T> : IForwardCursor<T>
    where T : allows ref struct
{
    bool TryInsert(T value);
    RefOption<T> TryRemoveNext();
}

public interface IBackwardCursor<T>
    where T : allows ref struct
{
    bool AtStart { get; }
    RefOption<T> TryPeekPrevious();
    RefOption<T> TryPrevious();
}

public interface IBiDirectionalCursor<T> : IForwardCursor<T>, IBackwardCursor<T>
    where T : allows ref struct;

public ref struct SpanCursor<T>
{
    private readonly ReadOnlySpan<T> _span;
    private int _position;

    public SpanCursor(ReadOnlySpan<T> span)
    {
        _span = span;
        _position = 0;
    }

    public readonly int Position => _position;

    public readonly int Length => _span.Length;

    public readonly bool AtStart => _position == 0;

    public readonly bool AtEnd => _position == _span.Length;

    public readonly ReadOnlySpan<T> Before => _span[.._position];

    public readonly ReadOnlySpan<T> After => _span[_position..];

    public readonly Option<T> TryPeekNext()
    {
        if (_position < _span.Length)
            return _span[_position];
        return default;
    }

    public Option<T> TryNext()
    {
        if (_position < _span.Length)
        {
            var next = _span[_position];
            _position++;
            return next;
        }

        return default;
    }


    public readonly Option<T> TryPeekPrevious()
    {
        if (_position > 0)
            return _span[_position - 1];
        return default;
    }

    public Option<T> TryPrevious()
    {
        if (_position > 0)
        {
            var prev = _span[_position - 1];
            _position--;
            return prev;
        }

        return default;
    }
}