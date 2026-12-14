// Exception to Identifiers Require Correct Suffix

using ScrubJay.Collections.Iteration;
#pragma warning disable CA1710
// Only implements IEnumerable for fluent collection initialization support
#pragma warning disable CA1010

// ReSharper disable MergeCastWithTypeCheck

namespace ScrubJay.Text;

/// <summary>
///
/// </summary>
/// <remarks>
/// Supports <a href="https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/object-and-collection-initializers#collection-initializers">
/// fluent collection initialization</a>
/// </remarks>
[PublicAPI]
[InterpolatedStringHandler]
[StructLayout(LayoutKind.Auto)]
public ref struct TryFormatter : IEnumerable
{
    public static implicit operator TryFormatter(Span<char> destination) => new(destination);

    private Span<char> _destination;
    private int _position;
    private bool _hasFailed;

    private Span<char> Available
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _destination.Slice(_position);
    }

    private readonly int End
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _destination.Length;
    }

    public TryFormatter(Span<char> destination)
    {
        _destination = destination;
        _position = 0;
        _hasFailed = false;
    }

    public TryFormatter(Span<char> destination, int position)
    {
        if ((position < 0) || (position >= destination.Length))
            throw new ArgumentOutOfRangeException(nameof(position), position, "Position must be inside of span");
        _destination = destination;
        _position = position;
        _hasFailed = false;
    }

    private bool SetError()
    {
        _hasFailed = true;
        Clear();
        return false;
    }

#region Add

    [OverloadResolutionPriority(100)]
    public bool Add(char ch)
    {
        if (_hasFailed)
            return false;

        int pos = _position;
        int newPos = pos + 1;
        if (newPos <= End)
        {
            _destination[pos] = ch;
            _position = newPos;
            return true;
        }

        return SetError();
    }

    [OverloadResolutionPriority(90)]
    public bool Add(string? str)
    {
        if (_hasFailed)
            return false;

        if (str is null)
            return true;

        if (str.TryCopyTo(Available))
        {
            _position += str.Length;
            return true;
        }

        return SetError();
    }

    [OverloadResolutionPriority(80)]
    public bool Add(scoped text text)
    {
        if (_hasFailed)
            return false;

        if (text.TryCopyTo(Available))
        {
            _position += text.Length;
            return true;
        }

        return SetError();
    }

    [OverloadResolutionPriority(70)]
    public bool Add([InterpolatedStringHandlerArgument("")] ref TryFormatter formatter)
    {
        _destination = formatter._destination;
        _position = formatter._position;
        _hasFailed = formatter._hasFailed;
        return !_hasFailed;
    }

#if NET9_0_OR_GREATER
    [OverloadResolutionPriority(49)]
    public bool Add<T>(T? value, Constrain.AllowsRefStruct<T> _ = default)
        where T : allows ref struct
    {
        string? str = Anything.ToString(value);
        return Add(str);
    }
#endif

    [OverloadResolutionPriority(50)]
    public bool Add<T>(T? value, string? format = null, IFormatProvider? provider = null)
    {
        if (_hasFailed)
            return false;

        string? str;
        if (value is IFormattable)
        {
            // If the value can format itself directly into our buffer, do so
            if (value is ISpanFormattable)
            {
                if (!((ISpanFormattable)value).TryFormat(Available, out int charsWritten, format.AsSpan(), provider))
                {
                    return SetError();
                }

                _position += charsWritten;
                return true;
            }

            str = ((IFormattable)value).ToString(format, provider);
        }
        else
        {
            str = value?.ToString();
        }

        if (str is null)
            return true;

        if (str.TryCopyTo(Available))
        {
            _position += str.Length;
            return true;
        }

        return SetError();
    }

    [OverloadResolutionPriority(49)]
    public bool Add<T>(T? value, scoped text format = default, IFormatProvider? provider = null)
    {
        if (_hasFailed)
            return false;

        string? str;
        if (value is IFormattable)
        {
            // If the value can format itself directly into our buffer, do so
            if (value is ISpanFormattable)
            {
                if (!((ISpanFormattable)value).TryFormat(Available, out int charsWritten, format, provider))
                {
                    return SetError();
                }

                _position += charsWritten;
                return true;
            }

            str = ((IFormattable)value).ToString(format.AsString(), provider);
        }
        else
        {
            str = value?.ToString();
        }

        if (str is null)
            return true;

        if (str.TryCopyTo(Available))
        {
            _position += str.Length;
            return true;
        }

        return SetError();
    }

    [OverloadResolutionPriority(60)]
    public bool Add<T>((T? Value, string? Format) valueTuple)
        => Add<T>(valueTuple.Value, valueTuple.Format);

    [OverloadResolutionPriority(60)]
    public bool Add<T>(Tuple<T?, string?> tuple)
        => Add<T>(tuple.Item1, tuple.Item2);

    [OverloadResolutionPriority(60)]
    public bool Add<T>((T? Value, string? Format, IFormatProvider? Provider) valueTuple)
        => Add<T>(valueTuple.Value, valueTuple.Format, valueTuple.Provider);

    [OverloadResolutionPriority(60)]
    public bool Add<T>(Tuple<T?, string?, IFormatProvider?> tuple)
        => Add<T>(tuple.Item1, tuple.Item2, tuple.Item3);

#endregion

#region InterpolatedStringHandler

    public void AppendLiteral(string str) => Add(str);
    public void AppendFormatted(char ch) => Add(ch);
    public void AppendFormatted(string? str) => Add(str);
    public void AppendFormatted(scoped text txt) => Add(txt);
    public void AppendFormatted([InterpolatedStringHandlerArgument("")] ref TryFormatter formatter) => Add(ref formatter);
    public void AppendFormatted<T>(T? value, string? format = null) => Add<T>(value, format);

#if NET9_0_OR_GREATER
    public void AppendFormatted<T>(T? value, Constrain.AllowsRefStruct<T> _ = default)
        where T : allows ref struct
        => Add(value, _);
#endif

#endregion


    public void Clear()
    {
        _destination.Clear();
        _position = 0;
    }

    public bool TryCopyTo(Span<char> span) => _destination.Slice(0, _position).TryCopyTo(span);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<char> AsSpan() => _destination.Slice(0, _position);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public char[] ToArray() => _destination.Slice(0, _position).ToArray();

    public readonly bool TryFormat(out int charsWritten)
    {
        if (!_hasFailed)
        {
            charsWritten = _position;
            return true;
        }

        // remove any trace of us
        _destination.Clear();
        charsWritten = 0;
        return false;
    }

    public override string ToString() => _destination.Slice(0, _position).AsString();

    readonly IEnumerator IEnumerable.GetEnumerator()
    {
        return Iterate.Empty();
    }
}