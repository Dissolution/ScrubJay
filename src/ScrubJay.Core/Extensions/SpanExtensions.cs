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
    }
}

/// <summary>
/// Extensions on <see cref="ReadOnlySpan{T}"/>.
/// </summary>
[PublicAPI]
public static class ReadOnlySpanExtensions
{
    extension<T>(ReadOnlySpan<T> span)
    {
#region Indexing

        public Option<int> FindIndexOf(
            T item,
            bool firstToLast = true,
            Range? searchRange = null,
            IEqualityComparer<T>? itemComparer = null)
        {
            // resolve the search range
            if (!searchRange.TryGetOffsetAndLength(span.Length, out int offset, out int length))
                return default;

            var slice = span.Slice(offset, length);
            int i;
            if (firstToLast)
            {
                i = slice.IndexOf(item, itemComparer);
            }
            else
            {
                i = slice.LastIndexOf(item, itemComparer);
            }
            if (i < 0)
                return default;

            return i + offset;
        }

        public Option<int> FindIndexOf(
            scoped ReadOnlySpan<T> items,
            bool firstToLast = true,
            Range? searchRange = null,
            IEqualityComparer<T>? itemComparer = null)
        {
            if (items.Length == 0)
                return 0;

            // resolve the search range
            if (!searchRange.TryGetOffsetAndLength(span.Length, out int offset, out int length))
                return default;

            var slice = span.Slice(offset, length);
            int i;
            if (firstToLast)
            {
                i = slice.IndexOf(items, itemComparer);
            }
            else
            {
                i = slice.LastIndexOf(items, itemComparer);
            }

            if (i < 0)
                return default;

            return i + offset;
        }

        public Option<int> FindIndexOfAny(
            scoped ReadOnlySpan<T> items,
            bool firstToLast = true,
            Range? searchRange = null,
            IEqualityComparer<T>? itemComparer = null)
        {
            if (items.Length == 0)
                return 0;

            // resolve the search range
            if (!searchRange.TryGetOffsetAndLength(span.Length, out int offset, out int length))
                return default;

            var slice = span.Slice(offset, length);
            int i;
            if (firstToLast)
            {
                i = slice.IndexOfAny(items, itemComparer);
            }
            else
            {
                i = slice.LastIndexOfAny(items, itemComparer);
            }

            if (i < 0)
                return default;

            return i + offset;
        }

#endregion
    }
}