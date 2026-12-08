// ReSharper disable StaticMemberInGenericType
// ReSharper disable MethodOverloadWithOptionalParameter

namespace ScrubJay.Generics;

public static partial class Anything
{
    [OverloadResolutionPriority(100)]
    public static bool Is<V, T>(V value)
    {
        return value is T;
    }

    [OverloadResolutionPriority(100)]
    public static bool Is<V, T>(V value, [MaybeNullWhen(false)] out T typed)
    {
        if (value is T isType)
        {
            typed = isType;
            return true;
        }

        typed = default;
        return false;
    }

#if NET9_0_OR_GREATER
    [OverloadResolutionPriority(50)]
    public static bool Is<V, T>(V value, Constrain.AllowsRefStruct<V> _ = default)
        where V : allows ref struct
        where T : allows ref struct
    {
        if (typeof(V) == typeof(T))
            return true;
        if (typeof(V).IsByRefLike || typeof(T).IsByRefLike)
            return false;
        return UnsafeBox(value) is T;
    }

    [OverloadResolutionPriority(50)]
    public static bool Is<V, T>(V value, [MaybeNullWhen(false)] out T typed,
        Constrain.AllowsRefStruct<V> _ = default)
        where V : allows ref struct
        where T : allows ref struct
    {
        if (typeof(V) == typeof(T))
        {
            typed = Unsafe.As<V, T>(ref value);
            return true;
        }

        if (typeof(V).IsByRefLike || typeof(T).IsByRefLike)
        {
            typed = default;
            return false;
        }

        if (UnsafeBox(value) is T isType)
        {
            typed = isType;
            return true;
        }

        typed = default;
        return false;
    }
#endif
}