using ScrubJay.Enums;

namespace ScrubJay.Text.Building;

[PublicAPI]
public abstract class FluentTextBuilder<B> : TextWriter
    where B : FluentTextBuilder<B>, new()
{
    public static B Rent
    {
        [MustDisposeResource]
        get => new();
    }

    public static string CreateString(Action<B>? build)
    {
        if (build is not null)
        {
            using var builder = new B();
            build(builder);
            return builder.ToString();
        }

        return string.Empty;
    }

    protected internal abstract B Self { get; }

    protected FluentTextBuilder()
    {
    }

    protected FluentTextBuilder(int minCapacity) : base(minCapacity)
    {
    }

#region Whitespace

    /// <summary>
    /// Appends a <see cref="Environment.NewLine"/>
    /// </summary>
    /// <returns></returns>
    public virtual B NewLine()
    {
        WriteNewLine();
        return Self;
    }

    public virtual B NewLines(int count)
    {
        for (var i = 0; i < count; i++)
        {
            WriteNewLine();
        }

        return Self;
    }

#endregion

#region Append

    [OverloadResolutionPriority(100)]
    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public virtual B Append(char ch)
    {
        Write(ch);
        return Self;
    }

    [OverloadResolutionPriority(90)]
    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public virtual B Append(
        [HandlesResourceDisposal] [InterpolatedStringHandlerArgument("")]
#pragma warning disable IDE0060
        ref InterpolatedTextWriter interpolatedText)
#pragma warning restore IDE0060
    {
        Write(ref interpolatedText);
        return Self;
    }

    [OverloadResolutionPriority(80)]
    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public virtual B Append(scoped text txt)
    {
        Write(txt);
        return Self;
    }

    [OverloadResolutionPriority(70)]
    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public virtual B Append(string? str)
    {
        Write(str);
        return Self;
    }

    [OverloadResolutionPriority(50)]
    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public virtual B Append<T>(T? value)
    {
        Write<T>(value);
        return Self;
    }

#if NET9_0_OR_GREATER
    [OverloadResolutionPriority(49)]
    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public virtual B Append<T>(T? value, Constrain.AllowsRefStruct<T> _ = default)
        where T : allows ref struct
    {
        Write<T>(value, _);
        return Self;
    }
#endif


#region AppendLine

    [OverloadResolutionPriority(100)]
    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B AppendLine(char ch) => Append(ch).NewLine();

    [OverloadResolutionPriority(90)]
    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B AppendLine(string? str) => Append(str).NewLine();

    [OverloadResolutionPriority(80)]
    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B AppendLine(scoped text text) => Append(text).NewLine();

#endregion

#endregion

#region Format

    [OverloadResolutionPriority(100)]
    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public virtual B Format<SF>(SF? spanFormattable,
        text format = default,
        IFormatProvider? provider = default,
        Constrain.AllowsRefStruct.HasISpanFormattable<SF> _ = default)
        where SF : ISpanFormattable
#if NET9_0_OR_GREATER
        , allows ref struct
#endif
    {
        if (spanFormattable is null)
        {
            return Self;
        }

        int charsWritten;

        while (!spanFormattable.TryFormat(_chars.Slice(_position), out charsWritten, format, provider))
        {
            GrowBy(1);
        }

        _position += charsWritten;
        return Self;
    }

    [OverloadResolutionPriority(90)]
    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public virtual B Format<F>(F? formattable,
        string? format = default,
        IFormatProvider? provider = default,
        Constrain.AllowsRefStruct.HasIFormattable<F> _ = default)
        where F : IFormattable
#if NET9_0_OR_GREATER
        , allows ref struct
#endif
    {
        if (formattable is null)
        {
            return Self;
        }

        string str = formattable.ToString(format, provider);
        Write(str);
        return Self;
    }

    [OverloadResolutionPriority(50)]
    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public virtual B Format<T>(T? value,
        string? format = default,
        IFormatProvider? provider = default)
    {
        if (value is null)
        {
            return Self;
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
                return Self;
            }

            // constrained call avoiding boxing for value types
            str = ((IFormattable)value).ToString(format, provider);
        }
        else
        {
            str = value.ToString();
        }

        Write(str);
        return Self;
    }

#if NET9_0_OR_GREATER
    [OverloadResolutionPriority(30)]
    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Format<T>(T? value,
        string? format = default,
        IFormatProvider? provider = default,
        // ReSharper disable once MethodOverloadWithOptionalParameter
        Constrain.AllowsRefStruct<T> _ = default)
        where T : allows ref struct
    {
        string? str = Anything.Format<T>(value, format, provider);
        Write(str);
        return Self;
    }
#endif

#endregion

#region Repeat

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Repeat(int count, char ch)
    {
        if (count > 0)
        {
            Span<char> buffer = stackalloc char[count];
            buffer.Fill(ch);
            Write(buffer);
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Repeat(int count, string? str)
    {
        if (count > 0 && !string.IsNullOrEmpty(str))
        {
            var pos = _position;

            var newCapacity = pos + (str.Length * count);
            if (newCapacity > Capacity)
                GrowTo(newCapacity);

            for (var i = 0; i < count; i++)
            {
                str.CopyTo(_chars.AsSpan(pos));
                pos += str.Length;
            }

            _position = pos;
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Repeat(int count, scoped text txt)
    {
        if (count <= 0)
            return Self;
        int len = txt.Length;
        if (len == 0)
            return Self;

        var pos = _position;

        var newCapacity = pos + (len * count);
        if (newCapacity > Capacity)
            GrowTo(newCapacity);

        for (var i = 0; i < count; i++)
        {
            txt.CopyTo(_chars.AsSpan(pos));
            pos += len;
        }

        _position = pos;
        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Repeat<T>(int count, T? value)
    {
        if (count <= 0 || value is null)
            return Self;

        int start = _position;
        Write<T>(value);
        if (count == 1)
            return Self;

        int length = _position - start;
        if (length == 0)
            return Self;

        text valueText = _chars.Slice(start, length);
        var toAdd = length * (count - 1);
        EnsureCanAdd(toAdd);

        Span<char> dest = _chars;
        int pos = _position;
        for (var i = 1; i < count; i++)
        {
            valueText.CopyTo(dest.Slice(pos));
            pos += length;
        }

        _position = pos;
        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Repeat<T>(int count, T value, Action<B, T>? valueBuild)
    {
        if (count <= 0 || valueBuild is null)
            return Self;

        for (int i = 0; i < count; i++)
        {
            valueBuild(Self, value);
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Repeat(int count, Action<B>? build)
    {
        if (count <= 0 || build is null)
            return Self;

        for (int i = 0; i < count; i++)
        {
            build(Self);
        }

        return Self;
    }

#endregion

#region Align

    [PublicAPI]
    [StructLayout(LayoutKind.Auto)]
    public readonly struct AlignOptions
    {
        public static implicit operator AlignOptions(char padChar) => new(default, default, padChar);

        public static AlignOptions operator |(AlignOptions left, AlignOptions right)
        {
            return new(
                left._center || right._center,
                left._trim || right._trim,
                left._paddingChar != '\0' ? left._paddingChar : right._paddingChar);
        }

        public static readonly AlignOptions Center = new(true, default, default);
        public static readonly AlignOptions Trim = new(default, true, default);

        private readonly bool _center;
        private readonly bool _trim;
        private readonly char _paddingChar;

        private AlignOptions(bool center, bool trim, char paddingChar)
        {
            _center = center;
            _trim = trim;
            _paddingChar = paddingChar;
        }

        public void Deconstruct(out bool center, out bool trim, out char paddingChar)
        {
            center = _center;
            trim = _trim;
            paddingChar = _paddingChar != '\0' ? _paddingChar : ' ';
        }
    }

    private void WriteTrimmed(scoped text txt, int width, Alignment alignment)
    {
        int toCut = width - txt.Length;
        Debug.Assert(toCut > 0);
        int offset;
        if (alignment == Alignment.Right)
        {
            offset = toCut;
        }
        else if (alignment == Alignment.CenterLeft)
        {
            offset = (int)float.Floor(toCut / 2f);
        }
        else if (alignment == Alignment.CenterRight)
        {
            offset = (int)float.Ceiling(toCut / 2f);
        }
        else
        {
            // default is left
            offset = 0;
        }

        Write(txt.Slice(offset, width));
    }

    private void WritePadded(scoped text txt, int width, Alignment alignment, char padChar)
    {
        int padding = txt.Length - width;
        Debug.Assert(padding > 0);
        int offset;
        if (alignment == Alignment.Right)
        {
            offset = padding;
        }
        else if (alignment == Alignment.CenterLeft)
        {
            offset = (int)float.Floor(padding / 2f);
        }
        else if (alignment == Alignment.CenterRight)
        {
            offset = (int)float.Ceiling(padding / 2f);
        }
        else
        {
            // default is left
            offset = 0;
        }

        EnsureCanAdd(width);
        var avail = Available;
        avail.Slice(0, offset).Fill(padChar);
        txt.CopyTo(avail.Slice(offset));
        avail.Slice(offset + txt.Length).Fill(padChar);
        _position += width;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Align(
        scoped text txt,
        int width,
        AlignOptions options = default)
    {
        var (center, trim, paddingChar) = options;
        Alignment alignment = default;
        if (center)
        {
            alignment.AddFlag(Alignment.Center);
        }

        if (width < 0)
        {
            alignment.AddFlag(Alignment.Left);
            width = int.Abs(width);
        }
        else
        {
            alignment.AddFlag(Alignment.Right);
        }

        int txtLength = txt.Length;
        if (txtLength == width)
        {
            Write(txt);
        }
        else if (txtLength > width)
        {
            if (!trim)
            {
                Write(txt);
            }
            else
            {
                WriteTrimmed(txt, width, alignment);
            }
        }
        else
        {
            WritePadded(txt, width, alignment, paddingChar);
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Align(
        char ch,
        int width,
        AlignOptions options = default)
        => Align(ch.AsSpan(), width, options);

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Align(
        string? str,
        int width,
        AlignOptions options = default)
        => Align(str.AsSpan(), width, options);


//    public B AlignFormat<T>(
//        T? value,
//        int width,
//        string? format = null,
//        char paddingChar = ' ',
//        Alignment alignment = Alignment.Left)
//    {
//        if (width == 0)
//            return Append(value, format);
//
//        // if no alignment is specified, we use -width as Left, +width as Right (same as string.Format)
//        if (alignment == Alignment.None)
//        {
//            if (width < 0)
//            {
//                alignment = Alignment.Left;
//                width = -width;
//            }
//            else
//            {
//                alignment = Alignment.Right;
//            }
//        }
//
//        // Grab our position before formatting the value
//        int start = _text.Count;
//
//        // Format the value onto us
//        Append<T>(value, format);
//
//        // get end and length
//        int end = _text.Count;
//        int length = end - start;
//
//        // calculate the amount of padding we have to add
//        int padding = width - length;
//
//        // as per string.Format, if width < text, we just write the value, which we've done
//        if (padding <= 0)
//            return _builder;
//
//        // Fast path for padding == 1
//        if (padding == 1)
//        {
//            // we start off left-aligned
//            if (alignment.HasFlags(Alignment.Left))
//                return Append(paddingChar);
//            // shift one right
//            return Insert(start, paddingChar);
//        }
//
//        // We're already left-aligned
//        if (alignment == Alignment.Left)
//        {
//            return Repeat(padding, paddingChar);
//        }
//
//        // Everything after this point will involve some amount of insertion
//
//        // Easy shift to right-align
//        if (alignment == Alignment.Right)
//        {
//            return Insert(start, TextHelper.Repeat(padding, paddingChar));
//        }
//
//        // Assume centered at this point
//        Debug.Assert(alignment.HasFlags(Alignment.Center));
//
//        // if padding is even, pre + post are the same
//        if (padding.IsEven())
//        {
//            string pad = TextHelper.Repeat(MathHelper.HalfRoundDown(padding), paddingChar);
//            // Insert before, then just append after
//            return Insert(start, pad).Append(pad);
//        }
//
//        // padding is odd, we need to use bias
//        double half = padding / 2.0d;
//
//        int pre;
//        int post;
//
//        // Center w/Left Bias?
//        if (alignment.HasFlag(Alignment.Left))
//        {
//            pre = (int)Math.Floor(half);
//            post = (int)Math.Ceiling(half);
//        }
//        else
//        {
//            // Defaults to Center w/Right Bias
//            pre = (int)Math.Ceiling(half);
//            post = (int)Math.Floor(half);
//        }
//
//        // Insert pre before, append post behind
//        return Insert(start, TextHelper.Repeat(pre, paddingChar))
//            .Repeat(post, paddingChar);
//    }

#endregion

#region Insertion

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Insert(int index, char ch)
    {
        throw Ex.NotImplemented();
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Insert(Index index, char ch)
    {
        throw Ex.NotImplemented();
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Insert(int index, scoped text txt)
    {
        throw Ex.NotImplemented();
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Insert(Index index, scoped text txt)
    {
        throw Ex.NotImplemented();
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Insert(int index, string? str)
    {
        throw Ex.NotImplemented();
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Insert(Index index, string? str)
    {
        throw Ex.NotImplemented();
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Insert<T>(int index, T? value)
    {
        throw Ex.NotImplemented();
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Insert<T>(Index index, T? value)
    {
        throw Ex.NotImplemented();
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Insert(int index, Action<B>? build)
    {
        throw Ex.NotImplemented();
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Insert(Index index, Action<B>? build)
    {
        throw Ex.NotImplemented();
    }

#endregion

#region Allocate

#endregion

#region Enumeration

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Enumerate<T>(scoped ReadOnlySpan<T> values, Action<B, T>? itemBuild)
    {
        if (itemBuild is not null)
        {
            foreach (var value in values)
            {
                itemBuild(Self, value);
            }
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Enumerate<T>(T[]? values, Action<B, T>? itemBuild)
    {
        if (values is not null && itemBuild is not null)
        {
            foreach (var value in values)
            {
                itemBuild(Self, value);
            }
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Enumerate<T>(IEnumerable<T>? values, Action<B, T>? itemBuild)
    {
        if (values is not null && itemBuild is not null)
        {
            foreach (var value in values)
            {
                itemBuild(Self, value);
            }
        }

        return Self;
    }

#region Delimit

#region ReadOnlySpan<T> values

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Delimit<T>(char delimiter, scoped ReadOnlySpan<T> values, Action<B, T>? itemBuild)
    {
        if (itemBuild is null || values.IsEmpty)
            return Self;

        int len = values.Length;
        itemBuild(Self, values[0]);
        for (int i = 1; i < len; i++)
        {
            Write(delimiter);
            itemBuild(Self, values[i]);
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Delimit<T>(string? delimiter, scoped ReadOnlySpan<T> values, Action<B, T>? itemBuild)
    {
        if (itemBuild is null || values.IsEmpty)
            return Self;
        if (string.IsNullOrEmpty(delimiter))
            return Enumerate<T>(values, itemBuild);

        int len = values.Length;
        itemBuild(Self, values[0]);
        for (int i = 1; i < len; i++)
        {
            Write(delimiter);
            itemBuild(Self, values[i]);
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Delimit<T>(scoped text delimiter, scoped ReadOnlySpan<T> values, Action<B, T>? itemBuild)
    {
        if (itemBuild is null || values.IsEmpty)
            return Self;
        if (delimiter.IsEmpty)
            return Enumerate<T>(values, itemBuild);

        int len = values.Length;
        itemBuild(Self, values[0]);
        for (int i = 1; i < len; i++)
        {
            Write(delimiter);
            itemBuild(Self, values[i]);
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Delimit<T>(Action<B>? delimit, scoped ReadOnlySpan<T> values, Action<B, T>? itemBuild)
    {
        if (itemBuild is null || values.IsEmpty)
            return Self;
        if (delimit is null)
            return Enumerate<T>(values, itemBuild);

        int len = values.Length;
        itemBuild(Self, values[0]);
        for (int i = 1; i < len; i++)
        {
            delimit(Self);
            itemBuild(Self, values[i]);
        }

        return Self;
    }

#endregion

#region T[]? values

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Delimit<T>(char delimiter, T[]? values, Action<B, T>? itemBuild)
    {
        if (itemBuild is null || values is null)
            return Self;

        int len = values.Length;
        if (len == 0)
            return Self;

        itemBuild(Self, values[0]);
        for (int i = 1; i < len; i++)
        {
            Write(delimiter);
            itemBuild(Self, values[i]);
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Delimit<T>(string? delimiter, T[]? values, Action<B, T>? itemBuild)
    {
        if (itemBuild is null || values is null)
            return Self;
        if (string.IsNullOrEmpty(delimiter))
            return Enumerate<T>(values, itemBuild);

        int len = values.Length;
        if (len == 0)
            return Self;

        itemBuild(Self, values[0]);
        for (int i = 1; i < len; i++)
        {
            Write(delimiter);
            itemBuild(Self, values[i]);
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Delimit<T>(scoped text delimiter, T[]? values, Action<B, T>? itemBuild)
    {
        if (itemBuild is null || values is null)
            return Self;
        if (delimiter.IsEmpty)
            return Enumerate<T>(values, itemBuild);

        int len = values.Length;
        if (len == 0)
            return Self;

        itemBuild(Self, values[0]);
        for (int i = 1; i < len; i++)
        {
            Write(delimiter);
            itemBuild(Self, values[i]);
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Delimit<T>(Action<B>? delimit, T[]? values, Action<B, T>? itemBuild)
    {
        if (itemBuild is null || values is null)
            return Self;
        if (delimit is null)
            return Enumerate<T>(values, itemBuild);

        int len = values.Length;
        if (len == 0)
            return Self;

        itemBuild(Self, values[0]);
        for (int i = 1; i < len; i++)
        {
            delimit(Self);
            itemBuild(Self, values[i]);
        }

        return Self;
    }

#endregion


#region IEnumerable<T>? values

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Delimit<T>(char delimiter, IEnumerable<T>? values, Action<B, T>? itemBuild)
    {
        if (itemBuild is null || values is null)
            return Self;

        using var e = values.GetEnumerator();
        if (!e.MoveNext())
            return Self;

        itemBuild(Self, e.Current);
        while (e.MoveNext())
        {
            Write(delimiter);
            itemBuild(Self, e.Current);
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Delimit<T>(string? delimiter, IEnumerable<T>? values, Action<B, T>? itemBuild)
    {
        if (itemBuild is null || values is null)
            return Self;
        if (string.IsNullOrEmpty(delimiter))
            return Enumerate<T>(values, itemBuild);

        using var e = values.GetEnumerator();
        if (!e.MoveNext())
            return Self;

        itemBuild(Self, e.Current);
        while (e.MoveNext())
        {
            Write(delimiter);
            itemBuild(Self, e.Current);
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Delimit<T>(scoped text delimiter, IEnumerable<T>? values, Action<B, T>? itemBuild)
    {
        if (itemBuild is null || values is null)
            return Self;
        if (delimiter.IsEmpty)
            return Enumerate<T>(values, itemBuild);

        using var e = values.GetEnumerator();
        if (!e.MoveNext())
            return Self;

        itemBuild(Self, e.Current);
        while (e.MoveNext())
        {
            Write(delimiter);
            itemBuild(Self, e.Current);
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Delimit<T>(Action<B>? delimit, IEnumerable<T>? values, Action<B, T>? itemBuild)
    {
        if (itemBuild is null || values is null)
            return Self;
        if (delimit is null)
            return Enumerate<T>(values, itemBuild);

        using var e = values.GetEnumerator();
        if (!e.MoveNext())
            return Self;

        itemBuild(Self, e.Current);
        while (e.MoveNext())
        {
            delimit(Self);
            itemBuild(Self, e.Current);
        }

        return Self;
    }

#endregion

#endregion

#endregion

#region Removal

    public Option<char> TryRemoveAt(int index)
    {
        if ((uint)index < (uint)_position)
        {
            var written = Written;
            char ch = written[index];
            written.Slice(index + 1).CopyTo(written.Slice(index));
            _position -= 1;
            return ch;
        }

        return default;
    }

    public Option<char> TryRemoveAt(Index index)
    {
        if (index.TryGetOffset(_position, out var offset))
        {
            var written = Written;
            char ch = written[offset];
            written.Slice(offset + 1).CopyTo(written.Slice(offset));
            _position -= 1;
            return ch;
        }

        return default;
    }

    public Option<string> TryRemoveAt(Range range)
    {
        if (range.TryGetOffsetAndLength(_position, out var offset, out var length))
        {
            var written = Written;
            string str = written.Slice(offset, length).AsString();
            written.Slice(offset + length).CopyTo(written.Slice(offset));
            _position -= length;
            return str;
        }

        return default;
    }

    public Option<string> TryRemoveFirst(int count)
    {
        if (count < 0 || count > _position)
            return default;
        var written = Written;
        string str = written.AsString(0, count);
        written.Slice(count).CopyTo(written);
        _position -= count;
        return str;
    }

    public Option<string> TryRemoveLast(int count)
    {
        if (count < 0 || count > _position)
            return default;
        var written = Written;
        string str = written.AsString(^count);
        _position -= count;
        return str;
    }

    public Option<string> TryRemoveLastIf(char ch)
    {
        var written = Written;
        if (written.EndsWith(ch))
        {
            string str = ch.AsString();
            _position -= 1;
            return str;
        }

        return default;
    }

    public Option<string> TryRemoveLastIf(scoped text txt)
    {
        var written = Written;
        if (written.EndsWith(txt, StringComparison.Ordinal))
        {
            string str = txt.AsString();
            _position -= 1;
            return str;
        }

        return default;
    }

#endregion

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Clear()
    {
        _position = 0;
        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Invoke(Action<B>? build)
    {
        build?.Invoke(Self);
        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B Invoke<R>(Func<B, R>? build)
    {
        if (build is not null)
        {
            _ = build(Self);
        }
        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B If(bool condition, Action<B>? trueBuild, Action<B>? falseBuild = null)
    {
        if (condition)
        {
            trueBuild?.Invoke(Self);
        }
        else
        {
            falseBuild?.Invoke(Self);
        }
        return Self;
    }

    public B If(Func<bool>? predicate, Action<B>? trueBuild, Action<B>? falseBuild = null)
    {
        if (predicate is not null)
        {
            if (predicate())
            {
                trueBuild?.Invoke(Self);
            }
            else
            {
                falseBuild?.Invoke(Self);
            }
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B If<S>(S state, Func<S, bool>? predicate, Action<B, S>? trueBuild, Action<B, S>? falseBuild = null)
#if NET9_0_OR_GREATER
        where S : allows ref struct
#endif
    {
        if (predicate is not null)
        {
            if (predicate(state))
            {
                trueBuild?.Invoke(Self, state);
            }
            else
            {
                falseBuild?.Invoke(Self, state);
            }
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B IfNotNull<S>([AllowNull] S? state, Action<B, S>? notNullBuild, Action<B>? nullBuild = null)
    {
        if (state is not null)
        {
            notNullBuild?.Invoke(Self, state);
        }
        else
        {
            nullBuild?.Invoke(Self);
        }

        return Self;
    }

    [MustUseReturnValue(IsFluentBuilderMethod = true)]
    public B IfNotEmpty<T>(scoped ReadOnlySpan<T> span, Action<B, ReadOnlySpan<T>>? notEmptyBuild, Action<B>? emptyBuild = null)
    {
        if (span.IsEmpty)
        {
            emptyBuild?.Invoke(Self);
        }
        else
        {
            notEmptyBuild?.Invoke(Self, span);
        }

        return Self;
    }
}