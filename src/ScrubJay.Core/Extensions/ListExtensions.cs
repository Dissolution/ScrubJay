namespace ScrubJay.Extensions;

[PublicAPI]
public static class ListExtensions
{
    [return: NotNullIfNotNull(nameof(list))]
    public static string? AsString(this IList<char>? list)
    {
        if (list is null)
            return null;

#if NETFRAMEWORK || NETSTANDARD2_0
        Span<char> span = stackalloc char[list.Count];
        for (int i = list.Count - 1; i >= 0; i--)
        {
            span[i] = list[i];
        }
        return span.AsString();
#else
        return string.Create(list.Count, list, static (span, chars) =>
        {
            for (int i = chars.Count - 1; i >= 0; i--)
            {
                span[i] = chars[i];
            }
        });
#endif
    }
}