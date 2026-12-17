//
//
//using System.IO.Pipelines;
//
//[PublicAPI]
//public interface IReader<T>
//{
//    Result<T, Exception> TryRead();
//}
//
//
//
//
//
//public ref struct SpanReader<T> : IReader<T>
//{
//    private readonly ReadOnlySpan<T> _span;
//    private int _position;
//
//    public SpanReader(ReadOnlySpan<T> span)
//    {
//        _span = span;
//    }
//
//    public Result<T, Exception> TryRead()
//    {
//        if ((uint)_position < (uint)_span.Length)
//        {
//            var item = _span[_position];
//            _position++;
//            return item;
//        }
//
//        return Ex.InvalidOperation("There are no items available to read.");
//    }
//}