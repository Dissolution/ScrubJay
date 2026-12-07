namespace ScrubJay.Reflection.Extensions;

[PublicAPI]
public static class TypeExtensions
{
    extension(Type? type)
    {
        [return: NotNullIfNotNull(nameof(type))]
        public Type? MakeGeneric(params Type[]? genericTypes)
        {
            return type?.MakeGenericType(genericTypes ?? []);
        }

        [return: NotNullIfNotNull(nameof(type))]
        public Type? MakeGeneric<T1>()
#if NET9_0_OR_GREATER
            where T1 : allows ref struct
#endif
        {
            return type?.MakeGenericType(typeof(T1));
        }

        [return: NotNullIfNotNull(nameof(type))]
        public Type? MakeGeneric<T1, T2>()
#if NET9_0_OR_GREATER
            where T1 : allows ref struct
            where T2 : allows ref struct
#endif
        {
            return type?.MakeGenericType(typeof(T1), typeof(T2));
        }

        [return: NotNullIfNotNull(nameof(type))]
        public Type? MakeGeneric<T1, T2, T3>()
#if NET9_0_OR_GREATER
            where T1 : allows ref struct
            where T2 : allows ref struct
            where T3 : allows ref struct
#endif
        {
            return type?.MakeGenericType(typeof(T1), typeof(T2), typeof(T3));
        }
    }
}