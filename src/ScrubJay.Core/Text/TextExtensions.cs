//using ScrubJay.Text.Comparison;
//#pragma warning disable IDE0022
//
//namespace ScrubJay.Text;
//
///// <summary>
///// Extensions on <see cref="char"/>, <see cref="string"/>, <see cref="text">ReadOnlySpan&lt;char&gt;</see>, and other textual types
///// </summary>
//[PublicAPI]
//public static class TextExtensions
//{
//
//
//#region Matches
//
//    public static bool Matches(this char ch, char other, TextMatchOptions match)
//        => Matches(ch.AsSpan(), other.AsSpan(), match);
//
//    public static bool Matches(this string? str, string? value, TextMatchOptions match)
//        => Matches(str.AsSpan(), value.AsSpan(), match);
//
//    public static bool Matches(this text text, string? value, TextMatchOptions match)
//        => Matches(text, value.AsSpan(), match);
//
//    public static bool Matches(this text text, text value, TextMatchOptions match)
//    {
//        var comparison = match.StringComparison;
//
//        // Always match on exact
//        if (TextHelper.Equate(text, value, comparison))
//            return true;
//        if (match.Contains && TextHelper.Contains(text, value, comparison))
//            return true;
//        if (match.StartsWith && TextHelper.StartsWith(text, value, comparison))
//            return true;
//        if (match.EndsWith && TextHelper.EndsWith(text, value, comparison))
//            return true;
//
//        // does not meet specifications
//        return false;
//    }
//
//#endregion
//}
