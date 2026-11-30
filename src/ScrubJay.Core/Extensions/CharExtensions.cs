namespace ScrubJay.Extensions;

[PublicAPI]
public static class CharExtensions
{
    extension(char)
    {
        public static bool IsEndOfSentencePunctuation(char ch)
        {
            return ch is '.' or '!' or '?' or '…' or '‽';
        }
    }

    extension(in char ch)
    {
        /// <summary>
        /// Converts this <see cref="char"/> into a <see cref="ReadOnlySpan{T}">ReadOnlySpan&lt;char&gt;</see> containing it
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public text AsSpan()
        {
#if NET7_0_OR_GREATER
            return new text(in ch);
#else
        unsafe
        {
            fixed (char* pointer = &ch)
            {
                return new text(pointer, 1);
            }
        }
#endif
        }

        /// <summary>
        /// Gets this <see cref="char"/> as a <see cref="string"/>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string AsString() => new string(ch, 1);
    }
}