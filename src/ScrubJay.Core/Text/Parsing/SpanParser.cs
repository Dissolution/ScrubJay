using System.Globalization;
using ScrubJay.Collections;
using ScrubJay.Comparison;
using ScrubJay.Text.Building;

namespace ScrubJay.Text.Parsing;

[PublicAPI]
public ref struct SpanParser<T>
{
    private readonly ReadOnlySpan<T> _span;
    private int _position;
    private Exception? _error;

    public int RemainingCount => _span.Length - _position;

    public SpanParser(ReadOnlySpan<T> span)
    {
        _span = span;
    }

    [StackTraceHidden]
    private void ReportError(
        string? info = null,
        int? captureCount = null,
        [CallerMemberName] string? methodName = null,
        params object?[]? args)
    {
        Debug.Assert(_error is null);

        var remaining = _span.Slice(_position);
        int maxRemainingPreview;
        string? delimiter;

        if (typeof(T) == typeof(char))
        {
            int capture = captureCount ?? 16;
            maxRemainingPreview = int.Min(capture, remaining.Length);
            delimiter = null;
        }
        else
        {
            int capture = captureCount ?? 4;
            maxRemainingPreview = int.Min(capture, remaining.Length);
            delimiter = ", ";
        }

        var message = TextBuilder.Rent
            .Append($"{typeof(SpanParser<T>).Alias}.{methodName}(")
            .Delimit(", ", args, TB.Write)
            .Append(") failed")
            .IfNotEmpty<char>(info, static (b, i) => b.Write($": {i}."), TB.Write('.'))
            .NewLine()
            .Append($"  Position: {_position}:{_span.Length} ({remaining.Length} left)")
            .If(remaining,
                static rem => rem.Length > 0,
                (tb, rem) => tb
                    .NewLine()
                    .Append("  Next: ")
                    .Delimit(delimiter, rem.Slice(0, maxRemainingPreview), TB.Write)
                    .If(rem.Length > maxRemainingPreview, TB.Write(", ...")))
            .ToStringAndDispose();

        _error = new InvalidOperationException(message);
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool HasError() => _error is not null;

    public bool HasError([NotNullWhen(true)] out Exception? error)
    {
        error = _error;
        return error is not null;
    }


    public void MustBeAtEnd()
    {
        if (HasError() || _position == _span.Length)
            return;

        ReportError();
    }

    public void Match(T value)
    {
        if (HasError())
            return;

        if (_position < _span.Length && Relate.Equate(_span[_position], value))
        {
            _position++;
            return;
        }

        ReportError(args: value);
    }

    public void Match(scoped text txt, StringComparison comparison = StringComparison.Ordinal)
    {
        if (HasError())
            return;

        if (_position + txt.Length <= _span.Length)
        {
            var slice = _span.Slice(_position, txt.Length);
            if (Relate.Equate(txt, slice, comparison))
            {
                _position += txt.Length;
                return;
            }
        }

        ReportError($"Could not match \"{txt}\".", [txt.AsString(), comparison]);
    }

    public void ParsePartial<N>([MaybeNullWhen(false)] out N number)
        where N : INumberBase<N>
        => ParsePartial<N>(NumberStyles.Default<N>(), provider: null, out number);

    public void ParsePartial<N>(
        NumberStyles numberStyle,
        [MaybeNullWhen(false)] out N number)
        where N : INumberBase<N>
        => ParsePartial<N>(numberStyle, provider: null, out number);

    public void ParsePartial<N>(
        IFormatProvider? provider,
        [MaybeNullWhen(false)] out N number)
        where N : INumberBase<N>
        => ParsePartial<N>(NumberStyles.Default<N>(), provider, out number);

    public void ParsePartial<N>(
        NumberStyles numberStyle,
        IFormatProvider? provider,
        [MaybeNullWhen(false)] out N number)
        where N : INumberBase<N>
    {
        if (HasError())
        {
            number = default;
            return;
        }

        bool parsed = N.TryParsePartial(_span.Slice(_position), numberStyle, provider, out number!, out int charsConsumed);
        if (!parsed)
        {
            ReportError($"Could not ParsePartial<{typeof(N).Alias}>({numberStyle}, {provider})");
            return;
        }

        _position += charsConsumed;
    }

    public Result<T, TextParseError> CreateResult<T>(T value)
    {
        if (_error is not null)
            return _error;
        return value;
    }
}