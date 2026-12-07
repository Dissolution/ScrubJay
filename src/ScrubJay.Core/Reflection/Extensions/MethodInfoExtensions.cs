using System.Reflection;

namespace ScrubJay.Reflection.Extensions;

[PublicAPI]
public static class MethodInfoExtensions
{
    extension(MethodInfo? method)
    {
        [return: NotNullIfNotNull(nameof(method))]
        public MethodInfo? MakeGeneric(params Type[]? genericTypes)
        {
            return method?.MakeGenericMethod(genericTypes ?? []);
        }

        [return: NotNullIfNotNull(nameof(method))]
        public MethodInfo? MakeGeneric<T1>()
#if NET9_0_OR_GREATER
            where T1 : allows ref struct
#endif
        {
            return method?.MakeGenericMethod(typeof(T1));
        }

        [return: NotNullIfNotNull(nameof(method))]
        public MethodInfo? MakeGeneric<T1, T2>()
#if NET9_0_OR_GREATER
            where T1 : allows ref struct
            where T2 : allows ref struct
#endif
        {
            return method?.MakeGenericMethod(typeof(T1), typeof(T2));
        }

        [return: NotNullIfNotNull(nameof(method))]
        public MethodInfo? MakeGeneric<T1, T2, T3>()
#if NET9_0_OR_GREATER
            where T1 : allows ref struct
            where T2 : allows ref struct
            where T3 : allows ref struct
#endif
        {
            return method?.MakeGenericMethod(typeof(T1), typeof(T2), typeof(T3));
        }
    }
}