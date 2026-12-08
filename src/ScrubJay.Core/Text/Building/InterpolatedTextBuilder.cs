#pragma warning disable CA1715, IDE0250, IDE0251, MA0102, IDE0060, RCS1163

namespace ScrubJay.Text.Building;

/// <summary>
/// An InterpolatedStringHandler that writes to a <see cref="B"/>
/// </summary>
/// <typeparam name="B"></typeparam>
[PublicAPI]
[InterpolatedStringHandler]
public ref struct InterpolatedTextWriter
{
    private readonly ITextWriter _textWriter;
    private readonly bool _disposeWriter;

    [MustDisposeResource(true)]
    public InterpolatedTextWriter()
    {
        _textWriter = new TextBuilder();
        _disposeWriter = true;
    }

    [MustDisposeResource(true)]
    public InterpolatedTextWriter(int literalLength, int formattedCount)
    {
        _textWriter = new TextBuilder(literalLength + (formattedCount * 16));
        _disposeWriter = true;
    }

    [MustDisposeResource(false)]
    public InterpolatedTextWriter(ITextWriter textWriter)
    {
        _textWriter = textWriter;
        _disposeWriter = false;
    }

    [MustDisposeResource(false)]
    public InterpolatedTextWriter(int literalLength, int formattedCount, ITextWriter textWriter)
    {
        _textWriter = textWriter;
        _disposeWriter = false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendLiteral(string str)
    {
        _textWriter.Write(str);
    }

    [OverloadResolutionPriority(40)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted(char ch)
    {
        _textWriter.Write(ch);
    }

    [OverloadResolutionPriority(30)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted(string? str)
    {
        _textWriter.Write(str);
    }

    [OverloadResolutionPriority(20)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted(scoped text txt)
    {
        _textWriter.Write(txt);
    }

    [OverloadResolutionPriority(10)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted<T>(T? value)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        _textWriter.Write(Anything.ToString(value));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendFormatted<T>(T value, string? format)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        throw Ex.NotImplemented();
    }

    [HandlesResourceDisposal]
    public void Dispose()
    {
        if (_disposeWriter && _textWriter is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }

    [HandlesResourceDisposal]
    public string ToStringAndDispose()
    {
        string str = ToString();
        Dispose();
        return str;
    }

    public override string ToString()
    {
        return _textWriter!.ToString()!;
    }
}