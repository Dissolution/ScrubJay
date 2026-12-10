namespace ScrubJay.Reflection.Extensions;

[PublicAPI]
public static class TypeExtensions
{
    extension(Type? type)
    {
        public bool IsStatic
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => type is { IsAbstract: true, IsSealed: true };
        }

        public bool IsTuple
        {
            get
            {
#if !NETSTANDARD2_0
                return typeof(ITuple).IsAssignableFrom(type);
#else
                if (type is null || !type.IsGenericType)
                    return false;

                var gtd = type.GetGenericTypeDefinition();
                return
                    gtd == typeof(ValueTuple<>) ||
                    gtd == typeof(ValueTuple<,>) ||
                    gtd == typeof(ValueTuple<,,>) ||
                    gtd == typeof(ValueTuple<,,,>) ||
                    gtd == typeof(ValueTuple<,,,,>) ||
                    gtd == typeof(ValueTuple<,,,,,>) ||
                    gtd == typeof(ValueTuple<,,,,,,>) ||
                    gtd == typeof(ValueTuple<,,,,,,,>) ||
                    gtd == typeof(Tuple<>) ||
                    gtd == typeof(Tuple<,>) ||
                    gtd == typeof(Tuple<,,>) ||
                    gtd == typeof(Tuple<,,,>) ||
                    gtd == typeof(Tuple<,,,,>) ||
                    gtd == typeof(Tuple<,,,,,>) ||
                    gtd == typeof(Tuple<,,,,,,>) ||
                    gtd == typeof(Tuple<,,,,,,,>);
#endif
            }
        }
        
        /// <summary>
        /// Can instances of this <see cref="Type"/> be <see langword="null"/>?
        /// </summary>
        /// <remarks>
        /// A <see langword="null"/> <see cref="Type"/> will return <see langword="true"/>.
        /// </remarks>
        public bool CanBeNull
            => type is null || !type.IsValueType || Nullable.GetUnderlyingType(type) != null;
        
        
        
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