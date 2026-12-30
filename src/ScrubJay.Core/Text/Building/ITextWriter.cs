using ScrubJay.Collections.Iteration;

namespace ScrubJay.Text.Building;

[PublicAPI]
public interface ITextWriter : IBufferedWriter<char>
{
    void Write(string? str);
    void Write(scoped text txt);
}