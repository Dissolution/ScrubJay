// ReSharper disable InvokeAsExtensionMember

namespace ScrubJay.Comparison;

/* Relate.Equate.Text
 *
 * Textual types covered: char, string?, scoped ReadOnlySpan<char>
 */

public partial class Relate
{
#region (char, char)

    [OverloadResolutionPriority(250)]
    public static bool Equate(char left, char right)
        => left == right;

    [OverloadResolutionPriority(250)]
    public static bool Equate(char left, char right, StringComparison comparison)
    {
        if (comparison == StringComparison.Ordinal)
            return left == right;
        return MemoryExtensions.Equals(left.AsSpan(), right.AsSpan(), comparison);
    }

    [OverloadResolutionPriority(250)]
    public static bool Equate(char left, char right, IEqualityComparer<char>? comparer)
    {
        if (comparer is null)
            return left == right;
        return comparer.Equals(left, right);
    }

#endregion

#region (char, string?)

    [OverloadResolutionPriority(250)]
    public static bool Equate(char left, string? right)
    {
        return right is not null && right.Length == 1 && left == right[0];
    }

    [OverloadResolutionPriority(250)]
    public static bool Equate(char left, string? right, StringComparison comparison)
    {
        return right is not null && right.Length == 1 && Equate(left, right[0], comparison);
    }

    [OverloadResolutionPriority(250)]
    public static bool Equate(char left, string? right, IEqualityComparer<char>? comparer)
    {
        return right is not null && right.Length == 1 && Equate(left, right[0], comparer);
    }

#endregion

#region (char, text)

    [OverloadResolutionPriority(220)]
    public static bool Equate(char left, scoped text right)
    {
        return right.Length == 1 && left == right[0];
    }

    [OverloadResolutionPriority(220)]
    public static bool Equate(char left, scoped text right, StringComparison comparison)
    {
        return right.Length == 1 && Equate(left, right[0], comparison);
    
    }

    [OverloadResolutionPriority(220)]
    public static bool Equate(char left, scoped text right, IEqualityComparer<char>? comparer)
    {
        return right.Length == 1 && Equate(left, right[0], comparer);
    }

#endregion

#region (string?, char)

    [OverloadResolutionPriority(250)]
    public static bool Equate(string? left, char right)
    {
        return left is not null && left.Length == 1 && left[0] == right;
    }

    [OverloadResolutionPriority(250)]
    public static bool Equate(string? left, char right, StringComparison comparison)
    {
        return left is not null && left.Length == 1 && Equate(left[0], right, comparison);
    }

    [OverloadResolutionPriority(250)]
    public static bool Equate(string? left, char right, IEqualityComparer<char>? comparer)
    {
        return left is not null && left.Length == 1 && Equate(left[0], right, comparer);
    }

#endregion

#region (string?, string?)

    [OverloadResolutionPriority(250)]
    public static bool Equate(string? left, string? right)
    {
        return string.Equals(left, right, StringComparison.Ordinal);
    }

    [OverloadResolutionPriority(250)]
    public static bool Equate(string? left, string? right, StringComparison comparison)
    {
        return string.Equals(left, right, comparison);
    }

    [OverloadResolutionPriority(250)]
    public static bool Equate(string? left, string? right, IEqualityComparer<char>? comparer)
    {
        return MemoryExtensions.SequenceEqual<char>(left, right, comparer);
    }

#endregion

#region (string?, text)

    [OverloadResolutionPriority(220)]
    public static bool Equate(string? left, scoped text right)
    {
        return left is not null && MemoryExtensions.Equals(left, right, StringComparison.Ordinal);
    }

    [OverloadResolutionPriority(220)]
    public static bool Equate(string? left, scoped text right, StringComparison comparison)
    {
        return left is not null && MemoryExtensions.Equals(left, right, comparison);
    }

    [OverloadResolutionPriority(220)]
    public static bool Equate(string? left, scoped text right, IEqualityComparer<char>? comparer)
    {
        return left is not null && MemoryExtensions.SequenceEqual<char>(left, right, comparer);
    }

#endregion

#region (text, char)

    [OverloadResolutionPriority(220)]
    public static bool Equate(scoped text left, char right)
    {
        return !left.IsEmpty && left[0] == right;
    }

    [OverloadResolutionPriority(220)]
    public static bool Equate(scoped text left, char right, StringComparison comparison)
    {
        return !left.IsEmpty && Equate(left[0], right, comparison);
    }

    [OverloadResolutionPriority(220)]
    public static bool Equate(scoped text left, char right, IEqualityComparer<char>? comparer)
    {
        return !left.IsEmpty && Equate(left[0], right, comparer);
    }

#endregion

#region (text, string?)

    [OverloadResolutionPriority(220)]
    public static bool Equate(scoped text left, string? right)
    {
        return right is not null && MemoryExtensions.Equals(left, right, StringComparison.Ordinal);
    }

    [OverloadResolutionPriority(220)]
    public static bool Equate(scoped text left, string? right, StringComparison comparison)
    {
        return right is not null && MemoryExtensions.Equals(left, right, comparison);
    }

    [OverloadResolutionPriority(220)]
    public static bool Equate(scoped text left, string? right, IEqualityComparer<char>? comparer)
    {
        return right is not null && MemoryExtensions.SequenceEqual<char>(left, right, comparer);
    }

#endregion

#region (text, text)

    [OverloadResolutionPriority(200)]
    public static bool Equate(scoped text left, scoped text right)
    {
        return MemoryExtensions.Equals(left, right, StringComparison.Ordinal);
    }

    [OverloadResolutionPriority(200)]
    public static bool Equate(scoped text left, scoped text right, StringComparison comparison)
    {
        return MemoryExtensions.Equals(left, right, comparison);
    }

    [OverloadResolutionPriority(200)]
    public static bool Equate(scoped text left, scoped text right, IEqualityComparer<char>? comparer)
    {
        return MemoryExtensions.SequenceEqual<char>(left, right, comparer);
    }

#endregion
}