// ReSharper disable InvokeAsExtensionMember

namespace ScrubJay.Comparison;

/* Relate.Compare.Text
 *
 * Textual types covered: char, string?, scoped ReadOnlySpan<char>
 */

public partial class Relate
{
#region (char, char)

    [OverloadResolutionPriority(250)]
    public static int Compare(char left, char right)
        => left - right;

    [OverloadResolutionPriority(250)]
    public static int Compare(char left, char right, StringComparison comparison)
    {
        if (comparison == StringComparison.Ordinal)
            return left - right;
        return MemoryExtensions.CompareTo(left.AsSpan(), right.AsSpan(), comparison);
    }

    [OverloadResolutionPriority(250)]
    public static int Compare(char left, char right, IComparer<char>? comparer)
    {
        if (comparer is null)
            return left - right;
        return comparer.Compare(left, right);
    }

#endregion

#region (char, string?)

    [OverloadResolutionPriority(250)]
    public static int Compare(char left, string? right)
    {
        return MemoryExtensions.CompareTo(left.AsSpan(), right.AsSpan(), StringComparison.Ordinal);
    }

    [OverloadResolutionPriority(250)]
    public static int Compare(char left, string? right, StringComparison comparison)
    {
        return MemoryExtensions.CompareTo(left.AsSpan(), right.AsSpan(), comparison);
    }

    [OverloadResolutionPriority(250)]
    public static int Compare(char left, string? right, IComparer<char>? comparer)
    {
        return MemoryExtensions.SequenceCompareTo<char>(left.AsSpan(), right.AsSpan(), comparer);
    }

#endregion

#region (char, text)

    [OverloadResolutionPriority(220)]
    public static int Compare(char left, scoped text right)
    {
        return MemoryExtensions.CompareTo(left.AsSpan(), right, StringComparison.Ordinal);
    }

    [OverloadResolutionPriority(220)]
    public static int Compare(char left, scoped text right, StringComparison comparison)
    {
        return MemoryExtensions.CompareTo(left.AsSpan(), right, comparison);
    }

    [OverloadResolutionPriority(220)]
    public static int Compare(char left, scoped text right, IComparer<char>? comparer)
    {
        return MemoryExtensions.SequenceCompareTo<char>(left.AsSpan(), right, comparer);
    }

#endregion

#region (string?, char)

    [OverloadResolutionPriority(250)]
    public static int Compare(string? left, char right)
    {
        return MemoryExtensions.CompareTo(left.AsSpan(), right.AsSpan(), StringComparison.Ordinal);
    }

    [OverloadResolutionPriority(250)]
    public static int Compare(string? left, char right, StringComparison comparison)
    {
        return MemoryExtensions.CompareTo(left.AsSpan(), right.AsSpan(), comparison);
    }

    [OverloadResolutionPriority(250)]
    public static int Compare(string? left, char right, IComparer<char>? comparer)
    {
        return MemoryExtensions.SequenceCompareTo<char>(left.AsSpan(), right.AsSpan(), comparer);
    }

#endregion

#region (string?, string?)

    [OverloadResolutionPriority(250)]
    public static int Compare(string? left, string? right)
    {
        return string.Compare(left, right, StringComparison.Ordinal);
    }

    [OverloadResolutionPriority(250)]
    public static int Compare(string? left, string? right, StringComparison comparison)
    {
        return string.Compare(left, right, comparison);
    }

    [OverloadResolutionPriority(250)]
    public static int Compare(string? left, string? right, IComparer<char>? comparer)
    {
        return MemoryExtensions.SequenceCompareTo<char>(left, right, comparer);
    }

#endregion

#region (string?, text)

    [OverloadResolutionPriority(220)]
    public static int Compare(string? left, scoped text right)
    {
        return MemoryExtensions.CompareTo(left, right, StringComparison.Ordinal);
    }

    [OverloadResolutionPriority(220)]
    public static int Compare(string? left, scoped text right, StringComparison comparison)
    {
        return MemoryExtensions.CompareTo(left, right, comparison);
    }

    [OverloadResolutionPriority(220)]
    public static int Compare(string? left, scoped text right, IComparer<char>? comparer)
    {
        return MemoryExtensions.SequenceCompareTo<char>(left, right, comparer);
    }

#endregion

#region (text, char)

    [OverloadResolutionPriority(220)]
    public static int Compare(scoped text left, char right)
    {
        return MemoryExtensions.CompareTo(left, right.AsSpan(), StringComparison.Ordinal);
    }

    [OverloadResolutionPriority(220)]
    public static int Compare(scoped text left, char right, StringComparison comparison)
    {
        return MemoryExtensions.CompareTo(left, right.AsSpan(), comparison);
    }

    [OverloadResolutionPriority(220)]
    public static int Compare(scoped text left, char right, IComparer<char>? comparer)
    {
        return MemoryExtensions.SequenceCompareTo<char>(left, right.AsSpan(), comparer);
    }

#endregion

#region (text, string?)

    [OverloadResolutionPriority(220)]
    public static int Compare(scoped text left, string? right)
    {
        return MemoryExtensions.CompareTo(left, right, StringComparison.Ordinal);
    }

    [OverloadResolutionPriority(220)]
    public static int Compare(scoped text left, string? right, StringComparison comparison)
    {
        return MemoryExtensions.CompareTo(left, right, comparison);
    }

    [OverloadResolutionPriority(220)]
    public static int Compare(scoped text left, string? right, IComparer<char>? comparer)
    {
        return MemoryExtensions.SequenceCompareTo(left, right, comparer);
    }

#endregion

#region (text, text)

    [OverloadResolutionPriority(200)]
    public static int Compare(scoped text left, scoped text right)
    {
        return MemoryExtensions.CompareTo(left, right, StringComparison.Ordinal);
    }

    [OverloadResolutionPriority(200)]
    public static int Compare(scoped text left, scoped text right, StringComparison comparison)
    {
        return MemoryExtensions.CompareTo(left, right, comparison);
    }

    [OverloadResolutionPriority(200)]
    public static int Compare(scoped text left, scoped text right, IComparer<char>? comparer)
    {
        return MemoryExtensions.SequenceCompareTo(left, right, comparer);
    }

#endregion
}