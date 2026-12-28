using System.Buffers;
using System.IO.Pipelines;
using ScrubJay.Collections.Iteration;
using ScrubJay.Delegates;
using ScrubJay.Enums;
using ScrubJay.Text.Building;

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

    public SpanCursor(ReadOnlySpan<T> span)
    {
        _span = span;
    }

#region Skip

    public bool TrySkipNext()
    {
        if (_position < _span.Length)
        {
            _position++;
            return true;
        }

        return false;
    }

    public bool TrySkipNext(int count)
    {
        throw Ex.NotImplemented();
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

#endregion

    public SpanReadResult<T> ReadWhile(CursorDelegates.PNItemsStepper<T> itemsStepper)
    {
        var pos = _position;
        var start = pos;
        var span = _span;

        int step;
        while ((uint)pos < (uint)span.Length && itemsStepper(span[..pos], span[pos..]).IsSome(out step))
        {
            pos += step;
        }

        int end = int.Clamp(pos, 0, span.Length);
        if (end < start)
            (end, start) = (start, end);
        var slice = span.Slice(start, end - start);
        return SpanReadResult<T>.Okay(slice, pos == 0, pos >= span.Length);
    }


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

    public bool TryReadNextInto(Span<T> buffer, out int itemsRead)
    {
        itemsRead = int.Min(_span.Length - _position, buffer.Length);
        if (itemsRead <= 0)
            return false;
        _span.Slice(_position, itemsRead).CopyTo(buffer);
        _position += itemsRead;
        return true;
    }

    public Option<int> TryReadNextInto(Span<T> buffer)
    {
        var itemsRead = int.Min(_span.Length - _position, buffer.Length);
        if (itemsRead <= 0)
            return default;
        _span.Slice(_position, itemsRead).CopyTo(buffer);
        _position += itemsRead;
        return itemsRead;
    }

#region ReadNextWhile

    public SpanReadResult<T> ReadNextWhile(CursorDelegates.ItemPredicate<T> nextItemPredicate)
    {
        int pos = _position;
        int start = pos;
        var span = _span;

        while (pos < span.Length && nextItemPredicate(span[pos]))
        {
            pos++;
        }

        _position = pos;
        int length = pos - start;
        var slice = span.Slice(start, length);
        return SpanReadResult<T>.Okay(slice, pos ==0, pos >= span.Length);
    }

    public SpanReadResult<T> ReadNextWhile(CursorDelegates.ItemStepper<T> nextItemStepper)
    {
        int pos = _position;
        int start = pos;
        var span = _span;

        int step;
        while ((uint)pos < (uint)span.Length && nextItemStepper(span[pos]).IsSome(out step))
        {
            pos += step;
        }

        _position = pos;
        int length = pos - start;
        var slice = span.Slice(start, length);
        return SpanReadResult<T>.Okay(slice, pos ==0, pos >= span.Length);
    }

    public SpanReadResult<T> ReadNextWhile(CursorDelegates.ItemsPredicate<T> nextItemsPredicate)
    {
        int pos = _position;
        int start = pos;
        var span = _span;
     
        while (pos < span.Length && nextItemsPredicate(span[pos..]))
        {
            pos++;
        }

        _position = pos;
        var slice = span.Slice(start, pos - start);
        return SpanReadResult<T>.Okay(slice, pos ==0, pos >= span.Length);
    }

    public SpanReadResult<T> ReadNextWhile(CursorDelegates.ItemsStepper<T> nextItemsStepper)
    {
        int pos = _position;
        int start = pos;
        var span = _span;
    
        int step;
        while ((uint)pos < (uint)span.Length && nextItemsStepper(span[pos..]).IsSome(out step))
        {
            pos += step;
        }

        _position = pos;
        var slice = span.Slice(start, pos - start);
        return SpanReadResult<T>.Okay(slice, pos ==0, pos >= span.Length);
    }

#endregion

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

    public bool TryReadPreviousInto(Span<T> buffer, out int itemsRead)
    {
        itemsRead = int.Min(_position, buffer.Length);
        if (itemsRead == 0)
            return false;
        _position -= itemsRead;
        _span.Slice(_position, itemsRead).CopyTo(buffer);
        return true;
    }

    public Option<int> TryReadPreviousInto(Span<T> buffer)
    {
        var itemsRead = int.Min(_position, buffer.Length);
        if (itemsRead == 0)
            return default;
        _position -= itemsRead;
        _span.Slice(_position, itemsRead).CopyTo(buffer);
        return itemsRead;
    }

#endregion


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