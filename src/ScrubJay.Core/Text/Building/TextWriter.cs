#pragma warning disable CA1816

using System.Buffers;
using ScrubJay.Collections.Pooling;

namespace ScrubJay.Text.Building;

[PublicAPI]
[MustDisposeResource]
public class TextWriter :
    ITextWriter,
    IBufferWriter<char>,
    IList<char>,
    IReadOnlyList<char>,
    ICollection<char>,
    IReadOnlyCollection<char>,
    IEnumerable<char>,
    IDisposable
{
    internal char[] _chars;
    internal int _position;


    int ICollection<char>.Count => Length;
    bool ICollection<char>.IsReadOnly => false;
    int IReadOnlyCollection<char>.Count => Length;
    char IReadOnlyList<char>.this[int index] => this[index];

    char IList<char>.this[int index]
    {
        get => this[index];
        set => this[index] = value;
    }

    public ref char this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref _chars.AsSpan(0, _position)[index];
    }

    public ref char this[Index index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref _chars.AsSpan(0, _position)[index];
    }

    public Span<char> this[Range range]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _chars.AsSpan(0, _position)[range];
    }

    /// <summary>
    /// Gets the total length of text written to this Builder
    /// </summary>
    public int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _position;
        set => _position = int.Clamp(value, 0, _chars.Length);
    }

    public int Capacity
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _chars.Length;
    }

    public Span<char> Written
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _chars.Slice(0, _position);
    }

    public Span<char> Available
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _chars.Slice(_position);
    }

    protected TextWriter()
    {
        _chars = [];
        _position = 0;
    }

    protected TextWriter(int minCapacity)
    {
        _chars = Collections.Pooling.ArrayNest<char>.Shared.Rent(minCapacity);
        _position = 0;
    }

#region Grow

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void GrowCore(int newCapacity)
    {
        Debug.Assert(Capacity == 0 || newCapacity > Capacity);
        char[] newArray = Collections.Pooling.ArrayNest<char>.Shared.Rent(newCapacity);
        _chars.Slice(0, _position).CopyTo(newArray);

        Collections.Pooling.ArrayNest<char>.Shared.Return(_chars);
        _chars = newArray;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public void GrowBy(int additionalChars)
    {
        if (additionalChars <= 0)
            return;
        var newCapacity = _chars.Length + additionalChars;
        GrowCore(newCapacity);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public void GrowTo(int minCapacity)
    {
        if (minCapacity <= Capacity)
            return;

        int newCapacity = int.Max(minCapacity, _chars.Length * 2);
        GrowCore(newCapacity);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public void Grow()
    {
        int newCapacity = (_chars.Length + _position) * 2;
        GrowCore(newCapacity);
    }

    public void EnsureCanAdd(int count)
    {
        if (count <= 0)
            return;

        int newPosition = _position + count;
        if (newPosition <= _chars.Length)
            return;

        GrowTo(newPosition);
    }

#endregion

#region GrowWrite

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void GrowThenWrite(char ch)
    {
        GrowBy(1);
        _chars[_position] = ch;
        _position++;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void GrowThenWrite(string str)
    {
        GrowBy(str.Length);
        str.CopyTo(_chars.Slice(_position));
        _position += str.Length;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void GrowThenWrite(scoped text txt)
    {
        GrowBy(txt.Length);
        txt.CopyTo(_chars.Slice(_position));
        _position += txt.Length;
    }

#endregion

#region ITextWriter

    void ICollection<char>.Add(char item) => Write(item);

    [OverloadResolutionPriority(40)]
    public virtual void Write(char ch)
    {
        if (_position < _chars.Length)
        {
            _chars[_position] = ch;
            _position++;
        }
        else
        {
            GrowThenWrite(ch);
        }
    }

    [OverloadResolutionPriority(30)]
    public virtual void Write(string? str)
    {
        if (str is not null)
        {
            if (str.TryCopyTo(_chars.Slice(_position)))
            {
                _position += str.Length;
            }
            else
            {
                GrowThenWrite(str);
            }
        }
    }

    [OverloadResolutionPriority(20)]
    public virtual void Write(text txt)
    {
        if (txt.TryCopyTo(_chars.Slice(_position)))
        {
            _position += txt.Length;
        }
        else
        {
            GrowThenWrite(txt);
        }
    }

    [OverloadResolutionPriority(15)]
    public void Write(
        [HandlesResourceDisposal] [InterpolatedStringHandlerArgument("")]
#pragma warning disable IDE0060
        ref InterpolatedTextWriter interpolatedText)
#pragma warning restore IDE0060
    {
        // It already wrote to us and does not need to be disposed
    }

    [OverloadResolutionPriority(10)]
    public virtual void Write<T>(T? value)
        => Write(value?.ToString());

#if NET9_0_OR_GREATER

    [OverloadResolutionPriority(9)]
    public virtual void Write<T>(T? value, Constrain.AllowsRefStruct<T> _ = default)
        where T : allows ref struct
        => Write(Anything.ToString<T>(value).AsSpan());
#endif

    public virtual void WriteFormatted<T>(T? value, string? format, IFormatProvider? provider)
    {
        if (value is null)
        {
            return;
        }

        string? str;
        if (value is IFormattable)
        {
            // If the value can format itself directly into our buffer, do so.
            if (value is ISpanFormattable)
            {
                int charsWritten;
                // constrained call avoiding boxing for value types
                while (!((ISpanFormattable)value).TryFormat(_chars.Slice(_position), out charsWritten, format, provider))
                {
                    GrowBy(1);
                }

                _position += charsWritten;
                return;
            }

            // constrained call avoiding boxing for value types
            str = ((IFormattable)value).ToString(format, provider);
        }
        else
        {
            str = value.ToString();
        }

        Write(str);
    }

    public virtual void WriteNewLine()
    {
        Write(Environment.NewLine);
    }

#endregion

#region IBufferWriter<char>

    Memory<char> IBufferWriter<char>.GetMemory(int sizeHint)
    {
        sizeHint = int.Max(sizeHint, 64);
        if (sizeHint + _position > _chars.Length)
        {
            GrowBy(sizeHint);
        }

        return new(_chars, _position, _chars.Length - _position);
    }

    Span<char> IBufferWriter<char>.GetSpan(int sizeHint)
    {
        sizeHint = int.Max(sizeHint, 64);
        if (sizeHint + _position > _chars.Length)
        {
            GrowBy(sizeHint);
        }

        return _chars.Slice(_position, sizeHint);
    }

    public void Advance(int count)
    {
        if (_position + (uint)count > _chars.Length)
            throw Ex.Operation($"Cannot advance {count} characters.");

        _position += count;
    }

    public bool TryAdvance(int count)
    {
        if (_position + (uint)count > _chars.Length)
            return false;

        _position += count;
        return true;
    }

    public Span<char> AllocateSpan(int minCapacity)
    {
        minCapacity = int.Max(minCapacity, ArrayNest<char>.Shared.MinArrayLength);
        if (minCapacity + _position > _chars.Length)
        {
            GrowBy(minCapacity);
        }

        Debug.Assert(Capacity >= minCapacity);
        return _chars.Slice(_position);
    }

    public Memory<char> AllocateMemory(int minCapacity)
    {
        minCapacity = int.Max(minCapacity, ArrayNest<char>.Shared.MinArrayLength);
        if (minCapacity + _position > _chars.Length)
        {
            GrowBy(minCapacity);
        }

        Debug.Assert(Capacity >= minCapacity);
        return new Memory<char>(_chars, _position, _chars.Length - _position);
    }

    public Span<char> GetWriteBuffer(int capacity)
    {
        if (capacity <= 0)
            return [];
        int minCapacity = _position + capacity;
        if (minCapacity > _chars.Length)
            GrowTo(minCapacity);
        Debug.Assert(Capacity >= capacity);
        return _chars.Slice(_position, capacity);
    }

#endregion

#region misc interfaces

    bool ICollection<char>.Contains(char item)
    {
        return Written.Contains(item);
    }

    bool ICollection<char>.Remove(char item) => throw Ex.NotImplemented();

    int IList<char>.IndexOf(char item)
    {
        return Written.FindIndexOf(item).SomeOr(-1);
    }

    void IList<char>.Insert(int index, char item)
    {
        throw Ex.NotImplemented();
    }

    void IList<char>.RemoveAt(int index)
    {
        throw Ex.NotImplemented();
    }

    void ICollection<char>.Clear()
    {
        _position = 0;
    }

    void ICollection<char>.CopyTo(char[] array, int arrayIndex)
    {
        //Validate.CanCopyTo(array, arrayIndex, _text.Count).ThrowIfError();
        //_ = _text.TryCopyTo(array.AsSpan(arrayIndex));
        throw Ex.NotImplemented();
    }

    IEnumerator IEnumerable.GetEnumerator() => throw Ex.NotImplemented();

    IEnumerator<char> IEnumerable<char>.GetEnumerator() => throw Ex.NotImplemented();

#endregion


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<char> AsSpan() => _chars.Slice(0, _position);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public text AsText() => _chars.Slice(0, _position);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public char[] ToArray() => _chars.Slice(0, _position).ToArray();


    public bool TryCopyTo(scoped Span<char> destination)
    {
        return Written.TryCopyTo(destination);
    }


    [HandlesResourceDisposal]
    public virtual void Dispose()
    {
        _position = 0;
        char[] toReturn = Interlocked.Exchange(ref _chars, []);
        Collections.Pooling.ArrayNest<char>.Shared.Return(toReturn);
    }

    [HandlesResourceDisposal]
    public string ToStringAndDispose()
    {
        string str = ToString();
        Dispose();
        return str;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString() => new string(_chars.Slice(0, _position));
}