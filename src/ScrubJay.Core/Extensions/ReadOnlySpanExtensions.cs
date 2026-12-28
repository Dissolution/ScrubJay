namespace ScrubJay.Extensions;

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
        
        public bool Any(Func<T, bool> predicate)
        {
            foreach (T item in span)
            {
                if (predicate(item))
                    return true;
            }
            return false;
        }
        
        public bool All(Func<T, bool> predicate)
        {
            foreach (T item in span)
            {
                if (!predicate(item))
                    return false;
            }
            return true;
        }
        
        public ReadOnlySpan<T> Slice(Index start)
        {
            int offset = start.GetOffset(span.Length);
            return span.Slice(offset);
        }
        
        public ReadOnlySpan<T> Slice(Index start, int length)
        {
            int offset = start.GetOffset(span.Length);
            return span.Slice(offset, length);
        }
        
        public ReadOnlySpan<T> Slice(Range range)
        {
            var (offset, length) = range.GetOffsetAndLength(span.Length);
            return span.Slice(offset, length);
        }
    }
}