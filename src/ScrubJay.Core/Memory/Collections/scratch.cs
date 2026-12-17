// ReSharper disable UnusedTypeParameter
namespace ScrubJay.Memory.Collections;

public interface IReader;

public interface IReader<T> : IReader
{
    Result<T, Exception> TryRead();
    Result<int, Exception> TryReadInto(Span<T> destination);
}

public interface IByteReader : IReader<byte>
{
    Result<T, Exception> TryReadUnmanaged<T>(Endianness endianness = Endianness.Default)
        where T : unmanaged;
}

public class StreamByteReader // : IByteReader
{
    private readonly Stream _stream;


    public ReadOnlySpan<byte> ReadExactly(int count)
    {
        if (count <= 0)
            return [];

        byte[] buffer = new byte[count];
        _stream.ReadExactly(buffer);
        return buffer;
    }

    public void Fill(Span<byte> destination)
    {
        _stream.ReadExactly(destination);
    }

    public string ReadString(int length, Encoding? encoding = null)
    {
        if (length <= 0)
            return string.Empty;

        Span<byte> buffer = stackalloc byte[length];
        _stream.ReadExactly(buffer);
        return (encoding ?? Encoding.UTF8).GetString(buffer);
    }

    public T ReadUnmanaged<T>(Endianness endianness = Endianness.Default)
        where T : unmanaged
    {
        var size = Unsafe.SizeOf<T>();
        Span<byte> buffer = stackalloc byte[size];
        _stream.ReadExactly(buffer);
        if (endianness.IsNonSystem)
            buffer.Reverse();
        return MemoryMarshal.Read<T>(buffer);
    }
}



public interface IWriter;
public interface IWriter<T> : IWriter;

public interface IByteWriter : IWriter<byte>
{
    
}

public class StreamByteWriter
{
    private readonly Stream _stream;

    public StreamByteWriter(Stream stream)
    {
        _stream = stream;
    }

    public void Write(scoped text txt, Encoding? encoding = null)
    {
        encoding ??= Encoding.UTF8;

        int byteCount = encoding.GetByteCount(txt);
        Span<byte> buffer = stackalloc byte[byteCount];
        int count = encoding.GetBytes(txt, buffer);
        Debug.Assert(count == byteCount);
        _stream.Write(buffer);
    }
}