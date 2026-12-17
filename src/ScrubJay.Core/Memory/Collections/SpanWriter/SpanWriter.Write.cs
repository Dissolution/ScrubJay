namespace ScrubJay.Memory.Collections.SpanWriter;

public ref partial struct SpanWriter<T>
{
#region (Try)Write

    public void Write(T item)
    {
        int pos = _position;
        int newPos = pos + 1;
        if (newPos <= _span.Length)
        {
            _span[pos] = item;
            _position = newPos;
            return;
        }

        throw GetWriteException("Write", 1);
    }

    public bool TryWrite(T item)
    {
        int pos = _position;
        int newPos = pos + 1;
        if (newPos <= _span.Length)
        {
            _span[pos] = item;
            _position = newPos;
            return true;
        }
        return false;
    }

#endregion

#region TryWriteAll

    public bool TryWriteAll(params ReadOnlySpan<T> items)
    {
        int pos = _position;
        int newPos = pos + items.Length;
        if (newPos <= _span.Length)
        {
            items.CopyTo(_span.Slice(pos));
            _position = newPos;
            return true;
        }
        return false;
    }

    public bool TryWriteAll(T[]? items)
    {
        if (items is null)
            return true;

        int pos = _position;
        int newPos = pos + items.Length;
        if (newPos <= _span.Length)
        {
            items.CopyTo(_span.Slice(pos));
            _position = newPos;
            return true;
        }
        return false;
    }

    public bool TryWriteAll(IEnumerable<T>? items)
    {
        if (items is null)
            return true;

        int pos = _position;
        var span = _span;

        if (items.TryGetNonEnumeratedCount(out int count))
        {
            int newPos = pos + count;
            if (newPos <= _span.Length)
            {
                foreach (var item in items)
                {
                    span[pos++] = item;
                }
                Debug.Assert(pos == newPos);
                _position = newPos;
                return true;
            }
            return false;
        }

        int start = pos; // if we fail we rollback writes to this point

        foreach (var item in items)
        {
            if (!TryWrite(item))
            {
                _position = start;
                return false;
            }
        }

        // _position has been updated by all the TryWrites
        return true;
    }

#endregion

#region (Try)WriteMost

    public Option<int> TryWriteMost(params ReadOnlySpan<T> items)
    {
        int pos = _position;
        int available = _span.Length - pos;
        if (available <= 0)
            return default;

        var toWrite = int.Min(available, items.Length);
        items.Slice(0, toWrite)
            .CopyTo(_span.Slice(pos));
        _position += toWrite;
        return toWrite;
    }

    public Option<int> TryWriteMost(T[]? items)
    {
        if (items is null)
            return 0;

        int pos = _position;
        int available = _span.Length - pos;
        if (available <= 0)
            return default;

        var toWrite = int.Min(available, items.Length);
        items.AsSpan(0, toWrite)
            .CopyTo(_span.Slice(pos));
        _position += toWrite;
        return toWrite;
    }

    public Option<int> TryWriteMost(IEnumerable<T>? items)
    {
        if (items is null)
            return 0;

        int count = 0;

        foreach (var item in items)
        {
            if (!TryWrite(item))
                break;

            count++;
        }

        return count;
    }

#endregion
}