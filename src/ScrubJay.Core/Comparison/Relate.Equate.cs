namespace ScrubJay.Comparison;

public static partial class Relate
{
    [OverloadResolutionPriority(100)]
    public static bool Equate<T>(ReadOnlySpan<T> left, ReadOnlySpan<T> right)
    {
        return MemoryExtensions.SequenceEqual(left, right);
    }

    [OverloadResolutionPriority(100)]
    public static bool Equate<T>(ReadOnlySpan<T> left, ReadOnlySpan<T> right, IEqualityComparer<T>? itemComparer)
    {
        return MemoryExtensions.SequenceEqual(left, right, itemComparer);
    }

    [OverloadResolutionPriority(95)]
    public static bool Equate<T>(T? left, T? right, Constrain.HasIEquatable<T> _ = default)
        where T : IEquatable<T>
    {
        if (left is null)
            return right is null;
        return left.Equals(right);
    }

    [OverloadResolutionPriority(95)]
    public static bool Equate<T>(T? left, T? right,
        IEqualityComparer<T>? comparer,
        Constrain.HasIEquatable<T> _ = default)
        where T : IEquatable<T>
    {
        if (comparer is null)
            return Equate<T>(left, right, _);
        return comparer.Equals(left, right);
    }

#if NET9_0_OR_GREATER
    [OverloadResolutionPriority(90)]
    public static bool Equate<T>(T? left, T? right, Constrain.AllowsRefStruct.HasIEquatable<T> _ = default)
        where T : IEquatable<T>, allows ref struct
    {
        if (left is null)
            return right is null;
        return left.Equals(right);
    }

    [OverloadResolutionPriority(90)]
    public static bool Equate<T>(T? left, T? right,
        IEqualityComparer<T>? comparer,
        Constrain.AllowsRefStruct.HasIEquatable<T> _ = default)
        where T : IEquatable<T>, allows ref struct
    {
        if (comparer is null)
            return Equate<T>(left, right, _);
        return comparer.Equals(left, right);
    }
#endif

    [OverloadResolutionPriority(85)]
    public static bool Equate<L, R>(L? left, R? right, Constrain.HasIEquatable<L, R> _ = default)
        where L : IEquatable<R>
    {
        if (left is null)
            return right is null;
        return left.Equals(right);
    }

#if NET9_0_OR_GREATER
    [OverloadResolutionPriority(80)]
    public static bool Equate<L, R>(L? left, R? right, Constrain.AllowsRefStruct.HasIEquatable<L, R> _ = default)
        where L : IEquatable<R>, allows ref struct
        where R : allows ref struct
    {
        if (left is null)
            return right is null;
        return left.Equals(right);
    }
#endif

    [OverloadResolutionPriority(75)]
    public static bool Equate<T>(T? left, T? right, Constrain.Unbounded<T> _ = default)
    {
        return EqualityComparer<T>.Default.Equals(left, right);
    }

    [OverloadResolutionPriority(75)]
    public static bool Equate<T>(T? left, T? right,
        IEqualityComparer<T>? comparer,
        Constrain.Unbounded<T> _ = default)
    {
        return (comparer ?? EqualityComparer<T>.Default).Equals(left, right);
    }

#if NET9_0_OR_GREATER
    [OverloadResolutionPriority(70)]
    public static bool Equate<T>(T? left, T? right, Constrain.AllowsRefStruct<T> _ = default)
        where T : allows ref struct
    {
        return Anything.Equals(left, right);
    }

    [OverloadResolutionPriority(70)]
    public static bool Equate<T>(T? left, T? right,
        IEqualityComparer<T>? comparer,
        Constrain.AllowsRefStruct<T> _ = default)
        where T : allows ref struct
    {
        if (comparer is not null)
            return comparer.Equals(left, right);
        return Anything.Equals(left, right);
    }
#endif

    [OverloadResolutionPriority(55)]
    public static bool Equate<T>(T? instance, object? other)
    {
        if (instance is null)
            return other is null;
        return instance.Equals(other);
    }

#if NET9_0_OR_GREATER
    [OverloadResolutionPriority(50)]
    public static bool Equate<T>(in T? instance, object? other)
        where T : allows ref struct
    {
        return Anything.Equals<T>(instance, other);
    }
#endif

    [OverloadResolutionPriority(25)]
    public static bool Equate(object? left, object? right)
    {
        // ReSharper disable once RedundantNameQualifier
        return object.Equals(left, right);
    }
}