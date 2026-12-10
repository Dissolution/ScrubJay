using System.Buffers;
using System.ComponentModel;
using ScrubJay.Collections.Pooling;

namespace ScrubJay.Text;

[PublicAPI]
public delegate void Interpolate(ref Interpolator text);

[PublicAPI]
public delegate void Interpolate<in T1>(ref Interpolator text, T1 arg1)
#if NET9_0_OR_GREATER
    where T1 : allows ref struct
#endif
;

[PublicAPI]
public delegate void Interpolate<in T1, in T2>(ref Interpolator text, T1 arg1, T2 arg2)
#if NET9_0_OR_GREATER
    where T1 : allows ref struct
    where T2 : allows ref struct
#endif
;

[PublicAPI]
[InterpolatedStringHandler]
[StructLayout(LayoutKind.Auto)]
public ref struct Interpolator : IBufferWriter<char>, IDisposable
{
    public static implicit operator string([HandlesResourceDisposal] Interpolator interpolator) => interpolator.ToStringAndDispose();

    [MustDisposeResource(false)]
    public static implicit operator Interpolator(Span<char> buffer) => new(buffer);

    public static string Interpolate([HandlesResourceDisposal] Interpolator interpolator)
    {
        return interpolator.ToStringAndDispose();
    }

    private char[]? _rentedArray;
    private Span<char> _chars;
    private int _position;

    public int Length
    {
        readonly get => _position;
        set => _position = int.Clamp(value, 0, _chars.Length);
    }

    public readonly int Capacity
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

    public ref char this[int index]
    {
        get
        {
            return ref _chars[Ensure.Index(index, _position)];
        }
    }

    public ref char this[Index index]
    {
        get
        {
            return ref _chars[Ensure.Index(index, _position)];
        }
    }

    public Interpolator()
    {
        _chars = _rentedArray = null;
        _position = 0;
    }

    public Interpolator(Span<char> initialBuffer)
    {
        _chars = initialBuffer;
        _rentedArray = null;
        _position = 0;
    }

    internal Interpolator(Interpolator interpolator)
    {
        _rentedArray = interpolator._rentedArray;
        _chars = interpolator._chars;
        _position = interpolator._position;
    }

    public Interpolator(int minCapacity)
    {
        _chars = _rentedArray = Collections.Pooling.ArrayNest<char>.Shared.Rent(minCapacity);
        _position = 0;
    }

    public Interpolator(int literalLength, int formattedCount)
    {
        _chars = _rentedArray = Collections.Pooling.ArrayNest<char>.Shared.Rent(literalLength + (formattedCount * 16));
        _position = 0;
    }

#pragma warning disable IDE0060
    public Interpolator(int literalLength, int formattedCount, Span<char> initialBuffer)
    {
        _chars = initialBuffer;
        _rentedArray = null;
        _position = 0;
    }

    internal Interpolator(int literalLength, int formattedCount, Interpolator interpolator)
    {
        _rentedArray = interpolator._rentedArray;
        _chars = interpolator._chars;
        _position = interpolator._position;
    }
#pragma warning restore IDE0060

#region Grow

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void GrowCore(int minCapacity)
    {
        Debug.Assert(minCapacity > _chars.Length);
        char[] newArray = ArrayNest<char>.Shared.Rent(minCapacity);

        _chars.Slice(0, _position).CopyTo(newArray);

        ArrayNest<char>.Shared.Return(_rentedArray);
        _chars = _rentedArray = newArray;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public void Grow() => GrowCore(_chars.Length * 2);

    [MethodImpl(MethodImplOptions.NoInlining)]
    public void GrowBy(int additionalChars)
    {
        if (additionalChars > 0)
        {
            GrowCore((_chars.Length + additionalChars) * 2);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public void GrowTo(int minCapacity)
    {
        int capacity = _chars.Length;
        if (minCapacity > capacity)
        {
            GrowCore(int.Max(minCapacity, capacity * 2));
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void EnsureCanAdd(int count)
    {
        if (count <= 0 || _position + count <= _chars.Length)
            return;
        GrowBy(count);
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
    public void Write(char ch)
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

    [OverloadResolutionPriority(80)]
    public void Write(scoped text txt)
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

    [OverloadResolutionPriority(90)]
    public void Write(string? str)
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

    [OverloadResolutionPriority(70)]
    public void Write<T>(T? value)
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
    public void Write<T>(T? value, Constrain.AllowsRefStruct<T> _ = default)
        where T : allows ref struct
        => Write(Anything.ToString(value));
#endif

    [OverloadResolutionPriority(95)]
    public void Write(
        [HandlesResourceDisposal] [InterpolatedStringHandlerArgument("")]
        ref Interpolator interpolatedText)
    {
        // the writing has already happened, we need to take back our variables
        _rentedArray = interpolatedText._rentedArray;
        _chars = interpolatedText._chars;
        _position = interpolatedText._position;
        // do not actually dispose interpolatedText
    }

#endregion

#region Format

    [OverloadResolutionPriority(100)]
    public void Format<SF>(SF? value, text format, IFormatProvider? provider = default, Constrain.AllowsRefStruct.HasISpanFormattable<SF> _ = default)
        where SF : ISpanFormattable
#if NET9_0_OR_GREATER
        , allows ref struct
#endif
    {
        if (value is null)
        {
            return;
        }

        int charsWritten;

        while (!value.TryFormat(_chars.Slice(_position), out charsWritten, format, provider))
        {
            GrowBy(1);
        }

        _position += charsWritten;
    }

    [OverloadResolutionPriority(90)]
    public void Format<F>(F? value, string? format, IFormatProvider? provider = default, Constrain.AllowsRefStruct.HasIFormattable<F> _ = default)
        where F : IFormattable
#if NET9_0_OR_GREATER
        , allows ref struct
#endif
    {
        if (value is null)
        {
            return;
        }

        string? str = value.ToString(format, provider);
        Write(str);
    }

    [OverloadResolutionPriority(50)]
    public void Format<T>(T? value, string? format, IFormatProvider? provider = default)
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

#if NET9_0_OR_GREATER
    [OverloadResolutionPriority(30)]
    // ReSharper disable once MethodOverloadWithOptionalParameter
    public void Format<T>(T? value, string? format, IFormatProvider? provider = default, Constrain.AllowsRefStruct<T> _ = default)
        where T : allows ref struct
    {
        string? str = Anything.Format<T>(value, format, provider);
        Write(str);
    }
#endif

#endregion

#region Align

    public void Align(char ch, int alignment)
    {
        bool leftAlign = false;
        if (alignment < 0)
        {
            leftAlign = true;
            alignment = -alignment;
        }

        int paddingRequired = alignment - 1;
        if (paddingRequired <= 0)
        {
            // The value is as large or larger than the required amount of padding,
            // so just write the value.
            AppendFormatted(ch);
            return;
        }

        // Write the value along with the appropriate padding.
        EnsureCanAdd(1 + paddingRequired);
        if (leftAlign)
        {
            _chars[_position] = ch;
            _position++;
            _chars.Slice(_position, paddingRequired).Fill(' ');
            _position += paddingRequired;
        }
        else
        {
            _chars.Slice(_position, paddingRequired).Fill(' ');
            _position += paddingRequired;
            _chars[_position] = ch;
            _position++;
        }
    }

    public void Align(string? str, int alignment)
    {
        if (str is null)
            return;

        bool leftAlign = false;
        if (alignment < 0)
        {
            leftAlign = true;
            alignment = -alignment;
        }

        int paddingRequired = alignment - str.Length;
        if (paddingRequired <= 0)
        {
            // The value is as large or larger than the required amount of padding,
            // so just write the value.
            AppendLiteral(str);
            return;
        }

        // Write the value along with the appropriate padding.
        EnsureCanAdd(str.Length + paddingRequired);
        if (leftAlign)
        {
            str.CopyTo(_chars.Slice(_position));
            _position += str.Length;
            _chars.Slice(_position, paddingRequired).Fill(' ');
            _position += paddingRequired;
        }
        else
        {
            _chars.Slice(_position, paddingRequired).Fill(' ');
            _position += paddingRequired;
            str.CopyTo(_chars.Slice(_position));
            _position += str.Length;
        }
    }

    public void Align(scoped text txt, int alignment)
    {
        bool leftAlign = false;
        if (alignment < 0)
        {
            leftAlign = true;
            alignment = -alignment;
        }

        int paddingRequired = alignment - txt.Length;
        if (paddingRequired <= 0)
        {
            // The value is as large or larger than the required amount of padding,
            // so just write the value.
            Write(txt);
            return;
        }

        // Write the value along with the appropriate padding.
        EnsureCanAdd(txt.Length + paddingRequired);
        if (leftAlign)
        {
            txt.CopyTo(_chars.Slice(_position));
            _position += txt.Length;
            _chars.Slice(_position, paddingRequired).Fill(' ');
            _position += paddingRequired;
        }
        else
        {
            _chars.Slice(_position, paddingRequired).Fill(' ');
            _position += paddingRequired;
            txt.CopyTo(_chars.Slice(_position));
            _position += txt.Length;
        }
    }

#endregion

#region InterpolatedStringHandler Methods

    private void AppendOrInsertAlignmentIfNeeded(int startingPos, int alignment)
    {
        Debug.Assert(startingPos >= 0 && startingPos <= _position);
        Debug.Assert(alignment != 0);

        int charsWritten = _position - startingPos;

        bool leftAlign = false;
        if (alignment < 0)
        {
            leftAlign = true;
            alignment = -alignment;
        }

        int paddingNeeded = alignment - charsWritten;
        if (paddingNeeded > 0)
        {
            EnsureCanAdd(paddingNeeded);

            if (leftAlign)
            {
                _chars.Slice(_position, paddingNeeded).Fill(' ');
            }
            else
            {
                _chars.Slice(startingPos, charsWritten).CopyTo(_chars.Slice(startingPos + paddingNeeded));
                _chars.Slice(startingPos, paddingNeeded).Fill(' ');
            }

            _position += paddingNeeded;
        }
    }


    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendLiteral(string str)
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

    [OverloadResolutionPriority(100)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted(char ch)
        => Write(ch);

    [OverloadResolutionPriority(100)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted(char ch, int alignment, string? _ = default)
        => Align(ch, alignment);

    [OverloadResolutionPriority(90)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted(string? str)
        => Write(str);

    [OverloadResolutionPriority(90)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted(string? str, int alignment, string? _ = default)
        => Align(str, alignment);

    [OverloadResolutionPriority(80)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted(text txt)
        => Write(txt);

    [OverloadResolutionPriority(80)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted(text txt, int alignment, string? _ = default)
        => Align(txt, alignment);

    [OverloadResolutionPriority(70)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void AppendFormatted(
        [HandlesResourceDisposal] [InterpolatedStringHandlerArgument("")]
        ref Interpolator interpolatedText)
    {
        // the writing has already happened, we need to take back our variables
        _rentedArray = interpolatedText._rentedArray;
        _chars = interpolatedText._chars;
        _position = interpolatedText._position;
    }

#region AppendFormatted primitives

    [OverloadResolutionPriority(60)]
    public void AppendFormatted(bool boolean)
    {
        if (boolean)
        {
            AppendLiteral("true");
        }
        else
        {
            AppendLiteral("false");
        }
    }


    [OverloadResolutionPriority(60)]
    public void AppendFormatted(byte u8,
        [StringSyntax("NumericFormat")] string? format = null)
    {
        int charsWritten;
        while (!u8.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }

    [OverloadResolutionPriority(60)]
    public void AppendFormatted(sbyte i8,
        [StringSyntax("NumericFormat")] string? format = null)
    {
        int charsWritten;
        while (!i8.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }


    [OverloadResolutionPriority(60)]
    public void AppendFormatted(short i16,
        [StringSyntax("NumericFormat")] string? format = null)
    {
        int charsWritten;
        while (!i16.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }


    [OverloadResolutionPriority(60)]
    public void AppendFormatted(ushort u16,
        [StringSyntax("NumericFormat")] string? format = null)
    {
        int charsWritten;
        while (!u16.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }


    [OverloadResolutionPriority(60)]
    public void AppendFormatted(int i32,
        [StringSyntax("NumericFormat")] string? format = null)
    {
        int charsWritten;
        while (!i32.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }


    [OverloadResolutionPriority(60)]
    public void AppendFormatted(uint u32,
        [StringSyntax("NumericFormat")] string? format = null)
    {
        int charsWritten;
        while (!u32.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }


    [OverloadResolutionPriority(60)]
    public void AppendFormatted(long i64,
        [StringSyntax("NumericFormat")] string? format = null)
    {
        int charsWritten;
        while (!i64.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }

    [OverloadResolutionPriority(60)]
    public void AppendFormatted(ulong u64,
        [StringSyntax("NumericFormat")] string? format = null)
    {
        int charsWritten;
        while (!u64.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }

#if NET7_0_OR_GREATER

    [OverloadResolutionPriority(60)]
    public void AppendFormatted(Int128 i128,
        [StringSyntax("NumericFormat")] string? format = null)
    {
        int charsWritten;
        while (!i128.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }

    [OverloadResolutionPriority(60)]
    public void AppendFormatted(UInt128 u128,
        [StringSyntax("NumericFormat")] string? format = null)
    {
        int charsWritten;
        while (!u128.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }
#endif

#if NET6_0_OR_GREATER

    [OverloadResolutionPriority(60)]
    public void AppendFormatted(Half f16,
        [StringSyntax("NumericFormat")] string? format = null)
    {
        int charsWritten;
        while (!f16.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }
#endif

    [OverloadResolutionPriority(60)]
    public void AppendFormatted(float f32,
        [StringSyntax("NumericFormat")] string? format = null)
    {
        int charsWritten;
        while (!f32.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }

    [OverloadResolutionPriority(60)]
    public void AppendFormatted(double f64,
        [StringSyntax("NumericFormat")] string? format = null)
    {
        int charsWritten;
        while (!f64.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }

    [OverloadResolutionPriority(60)]
    public void AppendFormatted(decimal dec,
        [StringSyntax("NumericFormat")] string? format = null)
    {
        int charsWritten;
        while (!dec.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }

    [OverloadResolutionPriority(60)]
    public void AppendFormatted(Guid value,
        [StringSyntax("GuidFormat")] string? format = null)
    {
        int charsWritten;
        while (!value.TryFormat(_chars.Slice(_position), out charsWritten, format))
        {
            Grow();
        }
        _position += charsWritten;
    }

#if NET6_0_OR_GREATER

    [OverloadResolutionPriority(60)]
    public void AppendFormatted(DateOnly date,
        [StringSyntax("DateOnlyFormat")] string? format = null)
    {
        int charsWritten;
        while (!date.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }
#endif

    [OverloadResolutionPriority(60)]
    public void AppendFormatted(DateTime value,
        [StringSyntax("DateTimeFormat")] string? format = null)
    {
        int charsWritten;
        while (!value.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }


    [OverloadResolutionPriority(60)]
    public void AppendFormatted(DateTimeOffset value,
        [StringSyntax("DateTimeFormat")] string? format = null)
    {
        int charsWritten;
        while (!value.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }

#if NET6_0_OR_GREATER
    [OverloadResolutionPriority(60)]
    public void AppendFormatted(TimeOnly time,
        [StringSyntax("TimeOnlyFormat")] string? format = null)
    {
        int charsWritten;
        while (!time.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }
#endif

    [OverloadResolutionPriority(60)]
    public void AppendFormatted(TimeSpan value,
        [StringSyntax("TimeSpanFormat")] string? format = null)
    {
        int charsWritten;
        while (!value.TryFormat(_chars.Slice(_position), out charsWritten, format, default))
        {
            Grow();
        }
        _position += charsWritten;
    }

#endregion


    [OverloadResolutionPriority(55)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted<E>(E @enum,
        [StringSyntax("EnumFormat")] string? format = null,
        Constrain.IsEnum<E> _ = default)
        where E : struct, Enum
    {
        int charsWritten;
        while (!Enum.TryFormat<E>(@enum, _chars.Slice(_position), out charsWritten, format))
        {
            Grow();
        }

        _position += charsWritten;
    }

    [OverloadResolutionPriority(50)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted<T>(T value)
        => Write<T>(value);

#if NET9_0_OR_GREATER
    [OverloadResolutionPriority(49)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    // ReSharper disable once MethodOverloadWithOptionalParameter
    public void AppendFormatted<T>(T value, Constrain.AllowsRefStruct<T> _ = default)
        where T : allows ref struct
        => Write<T>(value);
#endif

    [OverloadResolutionPriority(51)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted<T>(T value, string? format)
        => Format<T>(value, format);

    [OverloadResolutionPriority(51)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted<T>(T value, int alignment)
    {
        int start = _position;
        Write<T>(value);
        if (alignment != 0)
        {
            AppendOrInsertAlignmentIfNeeded(start, alignment);
        }
    }

    [OverloadResolutionPriority(51)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted<T>(T value, int alignment, string? format)
    {
        int start = _position;
        Format<T>(value, format);
        if (alignment != 0)
        {
            AppendOrInsertAlignmentIfNeeded(start, alignment);
        }
    }

    [OverloadResolutionPriority(51)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted<T>((T value, string? format) tuple)
        => Format<T>(tuple.value, tuple.format);

    [OverloadResolutionPriority(51)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted<T>((T value, string? format, IFormatProvider? provider) tuple)
        => Format<T>(tuple.value, tuple.format, tuple.provider);

#endregion

#region IBufferWriter<char> methods

    void IBufferWriter<char>.Advance(int count)
    {
        if ((uint)_position + (uint)count > _chars.Length)
            throw new InvalidOperationException($"Cannot advance {count} characters");

        _position += count;
    }

    Memory<char> IBufferWriter<char>.GetMemory(int sizeHint)
    {
        sizeHint = int.Max(sizeHint, 64);
        if (_rentedArray is null || sizeHint + _position > _chars.Length)
        {
            GrowBy(sizeHint);
            Debug.Assert(_rentedArray is not null);
        }

        return new(_rentedArray, _position, _rentedArray.Length - _position);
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

#endregion

    public void TrimLast(char match)
    {
        if (Written.EndsWith(match))
        {
            _position--;
        }
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<char> AsSpan() => _chars.Slice(0, _position);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly text AsText() => _chars.Slice(0, _position);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly char[] ToArray() => _chars.Slice(0, _position).ToArray();


    [HandlesResourceDisposal]
    public void Dispose()
    {
        char[]? toReturn = _rentedArray;
        this = default;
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
    public override readonly string ToString() => new string(_chars.Slice(0, _position));
}