namespace ScrubJay.Extensions;

/// <summary>
/// Extensions on <see cref="Span{T}"/>.
/// </summary>
[PublicAPI]
public static class SpanExtensions
{
    extension<T>(Span<T> span)
    {
        public bool TryGetFirst([MaybeNullWhen(false)] out T last)
        {
            if (!span.IsEmpty)
            {
                last = span[0];
                return true;
            }

            last = default;
            return false;
        }

        public Option<T> TryGetFirst()
        {
            if (!span.IsEmpty)
            {
                return span[0];
            }

            return default;
        }

        public bool TryGetLast([MaybeNullWhen(false)] out T last)
        {
            if (!span.IsEmpty)
            {
                last = span[^1];
                return true;
            }

            last = default;
            return false;
        }

        public Option<T> TryGetLast()
        {
            if (!span.IsEmpty)
            {
                return span[^1];
            }

            return default;
        }

        public Span<T> Slice(Index start)
        {
            int offset = start.GetOffset(span.Length);
            return span.Slice(offset);
        }
        
        public Span<T> Slice(Index start, int length)
        {
            int offset = start.GetOffset(span.Length);
            return span.Slice(offset, length);
        }
        
        public Span<T> Slice(Range range)
        {
            var (offset, length) = range.GetOffsetAndLength(span.Length);
            return span.Slice(offset, length);
        }
    }
}