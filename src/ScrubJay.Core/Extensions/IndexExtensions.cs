namespace ScrubJay.Extensions;

[PublicAPI]
public static class IndexExtensions
{
    extension(Index)
    {
        public static bool operator ==(Index left, Index right) => left.Equals(right);
        public static bool operator !=(Index left, Index right) => !left.Equals(right);
    }

    extension(Index index)
    {
        public bool IsUnbounded => index == Index.Start || index == Index.End;
    }
}