using ScrubJay.Collections;

namespace ScrubJay.Extensions;

[PublicAPI]
public static class TupleExtensions
{
    extension<T>(T tuple)
        where T : ITuple
    {
        public TupleEnumerable<T> AsEnumerable() => new(tuple);
        public TupleEnumerator<T> GetEnumerator() => new(tuple);
    }
}
