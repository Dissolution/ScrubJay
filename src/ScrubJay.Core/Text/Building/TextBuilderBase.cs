using ScrubJay.Collections.Pooling;

namespace ScrubJay.Text.Building;

[PublicAPI]
[MustDisposeResource]
public partial class TextBuilderBase
{
    internal char[] _chars;
    internal int _position;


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

    protected TextBuilderBase()
    {
        _chars = [];
        _position = 0;
    }

    protected TextBuilderBase(int minCapacity)
    {
        _chars = ArrayNest<char>.Shared.Rent(minCapacity);
        _position = 0;
    }

#region Grow

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void GrowCore(int newCapacity)
    {
        Debug.Assert(Capacity == 0 || newCapacity > Capacity);
        char[] newArray = ArrayNest<char>.Shared.Rent(newCapacity);
        _chars.Slice(0, _position).CopyTo(newArray);

        ArrayNest<char>.Shared.Return(_chars);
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

#region Write

    [OverloadResolutionPriority(100)]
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

    [OverloadResolutionPriority(90)]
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

    [OverloadResolutionPriority(80)]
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

    [OverloadResolutionPriority(70)]
    public virtual void Write<T>(T? value)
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
                while (!((ISpanFormattable)value).TryFormat(_chars.Slice(_position), out charsWritten, default, default))
                {
                    GrowBy(1);
                }

                _position += charsWritten;
                return;
            }

            // constrained call avoiding boxing for value types
            str = ((IFormattable)value).ToString(default, default);
        }
        else
        {
            str = value.ToString();
        }

        Write(str);
    }

#if NET9_0_OR_GREATER
    [OverloadResolutionPriority(60)]
    // ReSharper disable once MethodOverloadWithOptionalParameter
    public virtual void Write<T>(T? value, Constrain.AllowsRefStruct<T> _ = default)
        where T : allows ref struct
        => Write(Anything.ToString(value));
#endif

    //    [OverloadResolutionPriority(95)]
    //    public void Write(
    //        [HandlesResourceDisposal]
    //        [InterpolatedStringHandlerArgument("")] Interpolator interpolatedText)
    //    {
    //        // the writing has already happened, we need to take back our variables
    //        _rentedArray = interpolatedText._rentedArray;
    //        _chars = interpolatedText._chars;
    //        _position = interpolatedText._position;
    //        // do not actually dispose interpolatedText
    //    }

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

#endregion

    public void Advance(int count)
    {
        if (_position + (uint)count > _chars.Length)
            throw Ex.InvalidOperation($"Cannot advance {count} characters.");

        _position += count;
    }

    public bool TryAdvance(int count)
    {
        if (_position + (uint)count > _chars.Length)
            return false;

        _position += count;
        return true;
    }

    public Span<char> Allocate(int minCapacity)
    {
        minCapacity = int.Max(minCapacity, ArrayPoolNest<char>.Default.MinArrayLength);
        if (minCapacity + _position > _chars.Length)
        {
            GrowBy(minCapacity);
        }

        Debug.Assert(Capacity >= minCapacity);
        return _chars.Slice(_position);
    }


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
        ArrayNest<char>.Shared.Return(toReturn);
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