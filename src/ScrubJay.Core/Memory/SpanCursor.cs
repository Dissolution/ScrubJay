using ScrubJay.Collections.Iteration;

namespace ScrubJay.Memory;

[PublicAPI]
[StructLayout(LayoutKind.Auto)]
public ref struct SpanCursor<T> : IForwardCursor<T>, IBackwardCursor<T>
{
    private readonly ReadOnlySpan<T> _span;
    private int _position;

    public bool AtEndOfSequence => _position >= _span.Length;
    public bool AtStartOfSequence => _position == 0;

    public int Position => _position;

#region (Try)Read(Next|Previous)

    public bool TryReadNext([MaybeNullWhen(false)] out T value)
    {
        if (_position < _span.Length)
        {
            value = _span[_position];
            _position++;
            return true;
        }

        value = default;
        return false;
    }

    public ArsOption<T> TryReadNext() => TryReadNext(out var value) ? value : default!;

    public bool TryReadNext(int count, out ReadOnlySpan<T> slice)
    {
        int newPos = _position + count;
        if (newPos <= _span.Length)
        {
            slice = _span.Slice(_position, count);
            _position = newPos;
            return true;
        }

        slice = [];
        return false;
    }

    public ArsOption<ReadOnlySpan<T>> TryReadNext(int count)
    {
        int newPos = _position + count;
        if (newPos <= _span.Length)
        {
            var slice = _span.Slice(_position, count);
            _position = newPos;
            return slice;
        }

        return default;
    }


    public bool TryReadPrevious([MaybeNullWhen(false)] out T value)
    {
        int newPos = _position - 1;

        if (newPos >= 0)
        {
            value = _span[newPos];
            _position = newPos;
            return true;
        }

        value = default;
        return false;
    }

    public ArsOption<T> TryReadPrevious() => TryReadPrevious(out var value) ? value : default!;

    public bool TryReadPrevious(int count, out ReadOnlySpan<T> slice)
    {
        int newPos = _position - count;
        if (newPos >= 0)
        {
            slice = _span.Slice(newPos, count);
            _position = newPos;
            return true;
        }

        slice = [];
        return false;
    }

    public ArsOption<ReadOnlySpan<T>> TryReadPrevious(int count)
    {
        int newPos = _position - count;
        if (newPos >= 0)
        {
            var slice = _span.Slice(newPos, count);
            _position = newPos;
            return slice;
        }

        return default;
    }

#endregion

    public bool TrySkipNext()
    {
        if (_position < _span.Length)
        {
            _position++;
            return true;
        }

        return false;
    }


    public bool TryPeekNext([MaybeNullWhen(false)] out T value)
    {
        if (_position < _span.Length)
        {
            value = _span[_position];
            return true;
        }

        value = default;
        return false;
    }

    public bool TrySkipPrevious()
    {
        if (_position > 0)
        {
            _position--;
            return true;
        }

        return false;
    }


    public bool TryPeekPrevious([MaybeNullWhen(false)] out T value)
    {
        if (_position > 0)
        {
            value = _span[_position - 1];
            return true;
        }

        value = default;
        return false;
    }
}