namespace ScrubJay.Extensions;

/// <summary>
/// Extensions on <see cref="ReadOnlySpan{char}"/>.
/// </summary>
[PublicAPI]
public static class TextExtensions
{
    extension(text txt)
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public text Slice(Index index)
        {
            int offset = index.GetOffset(txt.Length);
            return txt.Slice(offset);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public text Slice(Index index, int length)
        {
            int offset = index.GetOffset(txt.Length);
            return txt.Slice(offset, length);
        }
    }

    extension(scoped text txt)
    {
#region Contains

#if !NET6_0_OR_GREATER
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(char ch)
        {
            return charSpan.IndexOf<char>(ch) >= 0;

        }
#endif

#if !NET10_0_OR_GREATER
        public bool Contains(char ch, IEqualityComparer<char>? comparer)
        {
            if (comparer is not null)
            {
                foreach (var c in charSpan)
                {
                    if (comparer.Equals(c, ch))
                        return true;
                }
                return false;
            }
            return charSpan.Contains(ch);
        }
#endif

        public bool Contains(in char ch, StringComparison comparison)
        {
            return txt.Contains(CharExtensions.AsSpan(ch), comparison);
        }

        public bool Contains(string? str)
        {
            return txt.Contains(str, StringComparison.Ordinal);
        }

        public bool Contains(scoped text other)
        {
            return txt.Contains(other, StringComparison.Ordinal);
        }

#endregion /Contains

#region Indexing

        public Option<int> FindIndexOf(
            char ch,
            bool firstToLast = true,
            Range? searchRange = null,
            StringComparison comparison = StringComparison.Ordinal)
        {
            // resolve the search range
            if (!searchRange.TryGetOffsetAndLength(txt.Length, out int offset, out int length))
                return default;

            var slice = txt.Slice(offset, length);
            int i;

            if (comparison == StringComparison.Ordinal)
            {
                if (firstToLast)
                {
                    i = slice.IndexOf(ch);
                }
                else
                {
                    i = slice.LastIndexOf(ch);
                }
            }
            else
            {
                var chSpan = ch.AsSpan();
                if (firstToLast)
                {
                    i = slice.IndexOf(chSpan, comparison);
                }
                else
                {
                    i = slice.LastIndexOf(chSpan, comparison);
                }
            }

            if (i < 0)
                return default;

            return i + offset;
        }

        public Option<int> FindIndexOf(
            scoped text match,
            bool firstToLast = true,
            Range? searchRange = null,
            StringComparison comparison = StringComparison.Ordinal)
        {
            if (match.Length == 0)
                return 0;

            // resolve the search range
            if (!searchRange.TryGetOffsetAndLength(txt.Length, out int offset, out int length))
                return default;

            var slice = txt.Slice(offset, length);
            int i;
            if (firstToLast)
            {
                i = slice.IndexOf(match, comparison);
            }
            else
            {
                i = slice.LastIndexOf(match, comparison);
            }

            if (i < 0)
                return default;

            return i + offset;
        }

        //public Option<int> FindIndexOfAny(
        //    scoped text characters,
        //    bool firstToLast = true,
        //    Range? searchRange = null,
        //    StringComparison comparison = StringComparison.Ordinal)
        //{
        //    if (characters.Length == 0)
        //        return 0;
//
        //    // resolve the search range
        //    if (!searchRange.TryGetOffsetAndLength(txt.Length, out int offset, out int length))
        //        return default;
//
        //    var slice = txt.Slice(offset, length);
        //    int i;
        //    if (firstToLast)
        //    {
        //        i = slice.IndexOfAny(characters, comparison);
        //    }
        //    else
        //    {
        //        i = slice.LastIndexOfAny(characters, comparison);
        //    }
//
        //    if (i < 0)
        //        return default;
//
        //    return i + offset;
        //}

#endregion

        /// <summary>
        /// Efficiently convert a <see cref="ReadOnlySpan{T}">ReadOnlySpan&lt;char&gt;</see> to a <see cref="string"/>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string AsString()
        {
#if NETFRAMEWORK || NETSTANDARD2_0
        unsafe
        {
            fixed (char* ptr = text)
            {
                return new string(ptr, 0, text.Length);
            }
        }
#else
            return new string(txt);
#endif
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string AsString(int start) => txt.Slice(start).AsString();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string AsString(Index start) => txt.Slice(start).AsString();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string AsString(int start, int length) => txt.Slice(start, length).AsString();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string AsString(Index start, int length) => txt.Slice(start, length).AsString();
    }
}