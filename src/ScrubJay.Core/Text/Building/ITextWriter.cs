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

    Span<char> GetWriteBuffer(int count);

    Span<char> AllocateSpan(int minCapacity);

    Span<char> IBufferWriter<char>.GetSpan(int sizeHint) => AllocateSpan(sizeHint);
}