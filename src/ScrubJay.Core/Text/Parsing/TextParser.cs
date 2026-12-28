using System.Globalization;
using ScrubJay.Collections;
using ScrubJay.Comparison;

namespace ScrubJay.Text.Parsing;

[PublicAPI]
public enum TextParserErrorMode
{
    FailFirst,
    Accumulate,
}

public sealed record class TextParseError
{
    public int Position { get; init; }
    public int RemainingCount { get; init; }
    public string? RemainingPreview { get; init; }

    public string? MethodName { get; init; }
    public View<object?> MethodArguments { get; init; }

    public string? Message { get; init; }
}

[PublicAPI]
public ref struct TextParser
{
    private readonly text _text;
    private int _position;
    private TextParseError? _error;

    public int RemainingCount => _text.Length - _position;

    public TextParser(text txt)
    {
        _text = txt;
    }

    private void SetError(
        string? message,
        object?[]? methodArgs = null,
        [CallerMemberName] string? methodName = null)
    {
        Debug.Assert(_error is null);

        _error = new TextParseError()
        {
            Position = _position,
            RemainingCount = RemainingCount,
            RemainingPreview = _text.Slice(_position).ToString(),
            MethodName = methodName,
            MethodArguments = View.Create(methodArgs),
            Message = message,
        };
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool HasError() => _error is not null;

    public bool HasError([NotNullWhen(true)] out TextParseError? error)
    {
        error = _error;
        return error is not null;
    }


    public void MustBeAtEnd()
    {
        if (HasError() || _position == _text.Length)
            return;

        SetError("TextParser is not at the end of the source text.");
    }

    public void Match(char ch)
    {
        if (HasError())
            return;

        if (_position < _text.Length && _text[_position] == ch)
        {
            _position++;
            return;
        }

        SetError($"Could not match '{ch}'.", [ch]);
    }

    public void Match(scoped text txt, StringComparison comparison = StringComparison.Ordinal)
    {
        if (HasError())
            return;

        if (_position + txt.Length <= _text.Length)
        {
            var slice = _text.Slice(_position, txt.Length);
            if (Relate.Equate(txt, slice, comparison))
            {
                _position += txt.Length;
                return;
            }
        }

        SetError($"Could not match \"{txt}\".", [txt.AsString(), comparison]);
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

        bool parsed = N.TryParsePartial(_text.Slice(_position), numberStyle, provider, out number!, out int charsConsumed);
        if (!parsed)
        {
            SetError($"Could not ParsePartial<{typeof(N).Alias}>({numberStyle}, {provider})");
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