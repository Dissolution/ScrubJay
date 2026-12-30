using System.Buffers;

namespace ScrubJay.Collections.Iteration;

[PublicAPI]
public interface IWriter<in T>
    where T : allows ref struct
{
}

[PublicAPI]
public interface IBufferedWriter<T> : IWriter<T>, IBufferWriter<T>
{
    void Advance() => this.Advance(1);

    void Write(T value);
    void WriteAll(params ReadOnlySpan<T> values);

    Span<T> AllocateSpan(int count);
    Memory<T> AllocateMemory(int count);
}

[PublicAPI]
public interface ILimitedWriter<T> : IWriter<T>
{
    int RemainingCapacity { get; }
    
    bool TryWrite(T value);
    bool TryWriteAll(ReadOnlySpan<T> values);
    bool TryWriteMost(ReadOnlySpan<T> values, out int valueWriteCount);
}