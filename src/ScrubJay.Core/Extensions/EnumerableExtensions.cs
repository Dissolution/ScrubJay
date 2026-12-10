namespace ScrubJay.Extensions;

[PublicAPI]
public static class EnumerableExtensions
{
    extension<T>(IEnumerable<T> enumerable)
    {
        public T One()
        {
            if (enumerable is IList<T> list)
            {
                if (list.Count == 1)
                {
                    return list[0];
                }

                throw Ex.InvalidOperation($"Attempt to get One item failed: There are {list.Count} items available.");
            }
            else if (enumerable.TryGetNonEnumeratedCount(out var count))
            {
                if (count == 1)
                {
                    using var e = enumerable.GetEnumerator();
                    _ = e.MoveNext();
                    return e.Current;
                }

                throw Ex.InvalidOperation($"Attempt to get One item failed: There are {count} items available.");
            }
            else
            {
                using var e = enumerable.GetEnumerator();
                if (!e.MoveNext())
                    throw Ex.InvalidOperation("Attempt to get One item failed: There are 0 items available.");
                var one = e.Current;
                if (e.MoveNext())
                    throw Ex.InvalidOperation("Attempt to get One item failed: There is more than 1 item available.");
                return one;
            }
        }

        public T OneOr(T fallback)
        {
            if (enumerable is IList<T> list)
            {
                if (list.Count == 1)
                {
                    return list[0];
                }

                return fallback;
            }
            else if (enumerable.TryGetNonEnumeratedCount(out var count))
            {
                if (count == 1)
                {
                    using var e = enumerable.GetEnumerator();
                    _ = e.MoveNext();
                    return e.Current;
                }

                return fallback;
            }
            else
            {
                using var e = enumerable.GetEnumerator();
                if (!e.MoveNext())
                    return fallback;
                var one = e.Current;
                if (e.MoveNext())
                    return fallback;
                return one;
            }
        }

        public T? OneOrDefault()
        {
            if (enumerable is IList<T> list)
            {
                if (list.Count == 1)
                {
                    return list[0];
                }

                return default;
            }
            else if (enumerable.TryGetNonEnumeratedCount(out var count))
            {
                if (count == 1)
                {
                    using var e = enumerable.GetEnumerator();
                    _ = e.MoveNext();
                    return e.Current;
                }

                return default;
            }
            else
            {
                using var e = enumerable.GetEnumerator();
                if (!e.MoveNext())
                    return default;
                var one = e.Current;
                if (e.MoveNext())
                    return default;
                return one;
            }
        }
    }
}