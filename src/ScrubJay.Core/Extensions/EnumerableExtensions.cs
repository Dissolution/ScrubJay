namespace ScrubJay.Extensions;

[PublicAPI]
public static class EnumerableExtensions
{
//    [return: NotNullIfNotNull(nameof(characters))]
//    public static string? AsString(this IEnumerable<char>? characters)
//    {
//        if (characters is null)
//            return null;
//
//        if (characters is ICollection<char> collection)
//        {
//            char[] chars = new char[collection.Count];
//            collection.CopyTo(chars, 0);
//            return new string(chars);
//        }
//
//        using var buffer = new TextBuffer();
//        foreach (char character in characters)
//        {
//            buffer.Add(character);
//        }
//
//        return buffer.Written.AsString();
//    }
}