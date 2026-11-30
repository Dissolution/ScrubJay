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
            {
                offset = 0;
                length = txt.Length;
            }

            int end = offset + length;

            // ordinal comparison is fast
            if (comparison == StringComparison.Ordinal)
            {
                if (firstToLast)
                {
                    for (var i = offset; i < end; i++)
                    {
                        if (txt[i] == ch)
                            return i;
                    }
                }
                else
                {
                    for (var i = end - 1; i >= offset; i--)
                    {
                        if (txt[i] == ch)
                            return i;
                    }
                }
            }
            else
            {
                // we have to use spans with other comparision types
                text chSpan = ch.AsSpan();

                if (firstToLast)
                {
                    for (var i = offset; i < end; i++)
                    {
                        if (txt.Slice(i, 1).Equals(chSpan, comparison))
                            return i;
                    }
                }
                else
                {
                    for (var i = end - 1; i >= offset; i--)
                    {
                        if (txt.Slice(i, 1).Equals(chSpan, comparison))
                            return i;
                    }
                }
            }
            return default;
        }

        public Option<int> FindIndexOf(
            scoped text subtext,
            bool firstToLast = true,
            Range? searchRange = null,
            StringComparison comparison = StringComparison.Ordinal)
        {
            int subtextLength = subtext.Length;
            if (subtextLength == 0)
                return 0;

            // resolve the search range
            if (!searchRange.TryGetOffsetAndLength(txt.Length, out int offset, out int length))
            {
                offset = 0;
                length = txt.Length;
            }

            if (firstToLast)
            {
                var i = txt.Slice(offset, length).IndexOf(subtext, comparison);

                if (i >= 0)
                {
                    return i + offset;
                }
            }
            else
            {
#if NET6_0_OR_GREATER
                var i = txt.Slice(offset, length).LastIndexOf(subtext, comparison);
#else
                int i;
                if (comparison == StringComparison.Ordinal)
                {
                    i = charSpan.Slice(offset, length).LastIndexOf(subtext);
                }
                else
                {
                    var f = subtext[0];
                    var slice = charSpan.Slice(offset, length);
                    for (i = slice.Length - subtextLength; i >= 0; i--)
                    {
                        if (subtext[i] == f && subtext.Slice(i, subtextLength).Equals(subtext, comparison))
                        {
                            goto fin;
                        }
                    }
                    return default;
                }

fin:
#endif

                if (i >= 0)
                {
                    return i + offset;
                }
            }

            return default;
        }

//        public Option<int> FindIndexOfAny(
//            scoped text characters,
//            bool firstToLast = true,
//            Range? searchRange = null,
//            StringComparison comparison = StringComparison.Ordinal)
//        {
//            throw new NotImplementedException();
//        }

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