using System.Buffers;

namespace ScrubJay.Text.Building;

[PublicAPI]
public interface ITextWriter : IBufferWriter<char>
{
    [OverloadResolutionPriority(40)]
    void Write(char ch);

    [OverloadResolutionPriority(30)]
    void Write(string? str)
        => Write(str.AsSpan());

    [OverloadResolutionPriority(20)]
    void Write(scoped text txt);

    [OverloadResolutionPriority(10)]
    void Write<T>(T? value)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
        => Write(Anything.ToString<T>(value).AsSpan());

    void WriteFormatted<T>(T? value, string? format = null, IFormatProvider? provider = null)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    ;

    void WriteDisplayed<T>(T? value)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    ;


    Span<char> GetWriteBuffer(int count);

    Span<char> Allocate(int minCapacity);

    Span<char> IBufferWriter<char>.GetSpan(int sizeHint) => Allocate(sizeHint);
}