//using System.Buffers;
//using System.IO.Pipelines;
//using System.Threading.Channels;
//using ScrubJay.Enums;
//
//namespace ScrubJay.IO;
//
//public interface IReader;
//
//public static class ReaderExtensions
//{
//    extension<R, T>(ref R reader)
//        where R : struct, IReader<T>, allows ref struct
//    {
//        public bool TryAdvance()
//        {
//            return reader.TryAdvance(1);
//        }
//
//        public bool TryRead([MaybeNullWhen(false)] out T value)
//        {
//            return reader.TryRead().Completed(out value);
//        }
//
//        public bool TryReadExactly(int count, out ReadOnlySequence<T> sequence)
//        {
//            return reader.TryReadExactly(count).Completed(out sequence);
//        }
//
//        public bool TryReadUpto(int count, out ReadOnlySequence<T> sequence)
//        {
//            return reader.TryReadUpto(count).Completed(out sequence);
//        }
//
//        public bool TryReadWhile(Func<T, bool> predicate, out ReadOnlySequence<T> sequence)
//        {
//            return reader.TryReadWhile(predicate).Completed(out sequence);
//        }
//
//        public bool TryReadUntil(Func<T, bool> predicate, out ReadOnlySequence<T> sequence)
//        {
//            return reader.TryReadUntil(predicate).Completed(out sequence);
//        }
//
//        public bool TryReadToEnd(out ReadOnlySequence<T> sequence)
//        {
//            return reader.TryReadToEnd().Completed(out sequence);
//        }
//    }
//
//    extension<R, T>(R? reader)
//        where R : class, IReader<T>
//    {
//        public bool TryAdvance()
//        {
//            if (reader is null)
//                return false;
//
//            return reader.TryAdvance(1);
//        }
//
//        public bool TryRead([MaybeNullWhen(false)] out T value)
//        {
//            if (reader is null)
//            {
//                value = default;
//                return false;
//            }
//
//            return reader.TryRead().Completed(out value);
//        }
//
//        public bool TryReadExactly(int count, out ReadOnlySequence<T> sequence)
//        {
//            if (reader is null)
//            {
//                sequence = ReadOnlySequence<T>.Empty;
//                return false;
//            }
//
//            return reader.TryReadExactly(count).Completed(out sequence);
//        }
//
//        public bool TryReadUpto(int count, out ReadOnlySequence<T> sequence)
//        {
//            if (reader is null)
//            {
//                sequence = ReadOnlySequence<T>.Empty;
//                return false;
//            }
//
//            return reader.TryReadUpto(count).Completed(out sequence);
//        }
//
//        public bool TryReadWhile(Func<T, bool> predicate, out ReadOnlySequence<T> sequence)
//        {
//            if (reader is null)
//            {
//                sequence = ReadOnlySequence<T>.Empty;
//                return false;
//            }
//
//            return reader.TryReadWhile(predicate).Completed(out sequence);
//        }
//
//        public bool TryReadUntil(Func<T, bool> predicate, out ReadOnlySequence<T> sequence)
//        {
//            if (reader is null)
//            {
//                sequence = ReadOnlySequence<T>.Empty;
//                return false;
//            }
//
//            return reader.TryReadUntil(predicate).Completed(out sequence);
//        }
//
//        public bool TryReadToEnd(out ReadOnlySequence<T> sequence)
//        {
//            if (reader is null)
//            {
//                sequence = ReadOnlySequence<T>.Empty;
//                return false;
//            }
//
//            return reader.TryReadToEnd().Completed(out sequence);
//        }
//    }
//}
//
//[PublicAPI]
//[Flags]
//public enum CountMatch : byte
//{
//    Exact = 0,
//    Upto = 1 << 0,
//}
//
//[PublicAPI]
//public interface IReader<T> : IReader, IEnumerator<T>, IEnumerator, IDisposable
//{
//    bool EndOfSource { get; }
//
//    Result<int, Exception> TryAdvance(int count, CountMatch countMatch = CountMatch.Exact);
//
//    bool CanPeek { get; }
//    Result<T, Exception> TryPeek();
//    Result<ReadOnlySequence<T>, Exception> TryPeekMany(int count, CountMatch countMatch = CountMatch.Exact);
//    Result<ReadOnlySequence<T>, Exception> TryPeekRemaining();
//
//    Result<T, Exception> TryRead();
//    Result<ReadOnlySequence<T>, Exception> TryReadMany(int count, CountMatch countMatch = CountMatch.Exact);
//    Result<ReadOnlySequence<T>, Exception> TryReadWhile(Func<T, bool> predicate);
//    Result<ReadOnlySequence<T>, Exception> TryReadRemaining();
//}
//
//[Flags]
//internal enum ReadResultFlags : byte
//{
//    Failed = 0,
//    Completed = 1 << 0,
//    Cancelled = 1 << 1,
//    EndOfSource = 1 << 2,
//}
//
//[PublicAPI]
//public readonly struct ReadResult<T>
//{
//    private readonly ReadResultFlags _flags;
//    private readonly T? _value;
//
//    public bool Completed() => _flags.HasFlags(ReadResultFlags.Completed);
//
//    public bool Completed([MaybeNullWhen(false)] out T value)
//    {
//        if (_flags.HasFlags(ReadResultFlags.Completed))
//        {
//            value = _value!;
//            return true;
//        }
//
//        value = default;
//        return false;
//    }
//
//    public bool Failed => !_flags.HasAnyFlags(ReadResultFlags.Completed, ReadResultFlags.Cancelled);
//    public bool Cancelled => _flags.HasFlags(ReadResultFlags.Cancelled);
//    public bool EndOfSource => _flags.HasFlags(ReadResultFlags.EndOfSource);
//
//    internal ReadResult(ReadResultFlags flags, T? value)
//    {
//        _flags = flags;
//        _value = value;
//    }
//}
//
//[PublicAPI]
//public readonly struct SequenceReadResult<T>
//{
//    private readonly ReadResultFlags _flags;
//    private readonly ReadOnlySequence<T> _sequence;
//
//    public bool Completed() => _flags.HasFlags(ReadResultFlags.Completed);
//
//    public bool Completed(out ReadOnlySequence<T> sequence)
//    {
//        if (_flags.HasFlags(ReadResultFlags.Completed))
//        {
//            sequence = _sequence;
//            return true;
//        }
//
//        sequence = ReadOnlySequence<T>.Empty;
//        return false;
//    }
//
//    public bool Failed => !_flags.HasAnyFlags(ReadResultFlags.Completed, ReadResultFlags.Cancelled);
//    public bool Cancelled => _flags.HasFlags(ReadResultFlags.Cancelled);
//    public bool EndOfSource => _flags.HasFlags(ReadResultFlags.EndOfSource);
//
//    internal SequenceReadResult(ReadResultFlags flags, ReadOnlySequence<T> sequence)
//    {
//        _flags = flags;
//        _sequence = sequence;
//    }
//}