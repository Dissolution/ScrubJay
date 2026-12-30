using ScrubJay.Comparison;
using ScrubJay.Errors.Arguments;
using ScrubJay.Text.Building;

namespace ScrubJay.Text.Parsing;

[PublicAPI]
public ref struct SpanParser<T>
{
    internal readonly ReadOnlySpan<T> _span;
    internal int _position;
    internal Exception? _error;

    public int Position
    {
        readonly get => _position;
        set => _position = int.Clamp(value, 0, _span.Length);
    }

    public ReadOnlySpan<T> PreviousItems
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _span.Slice(0, _position);
    }

    public ReadOnlySpan<T> NextItems
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _span.Slice(_position);
    }

    public int RemainingCount => _span.Length - _position;

    public SpanParser(ReadOnlySpan<T> span)
    {
        _span = span;
    }

    [StackTraceHidden]
    internal void ReportError(
        string? info = null,
        int? captureCount = null,
        [CallerMemberName] string? methodName = null,
        Arguments? args = null)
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

        ReportError(args: new() { value });
    }

    public void Match(T value, IEqualityComparer<T>? comparer)
    {
        if (HasError())
            return;

        if (_position < _span.Length && Relate.Equate(_span[_position], value, comparer))
        {
            _position++;
            return;
        }

        ReportError(args: new() { value, comparer });
    }

    public void Match(scoped ReadOnlySpan<T> values)
    {
        if (HasError())
            return;

        if (_position + values.Length <= _span.Length)
        {
            var slice = _span.Slice(_position, values.Length);
            if (Relate.Equate(values, slice))
            {
                _position += values.Length;
                return;
            }
        }

        ReportError(args: new() { values });
    }

    public void Match(scoped ReadOnlySpan<T> values, IEqualityComparer<T>? comparer)
    {
        if (HasError())
            return;

        if (_position + values.Length <= _span.Length)
        {
            var slice = _span.Slice(_position, values.Length);
            if (Relate.Equate(values, slice, comparer))
            {
                _position += values.Length;
                return;
            }
        }

        ReportError(args: new() { values, comparer });
    }

    public Result<V, Exception> CreateResult<V>(V value)
    {
        if (_error is null)
            return value;
        return _error;
    }
}