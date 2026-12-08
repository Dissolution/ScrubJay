// ReSharper disable StaticMemberInGenericType
// ReSharper disable MethodOverloadWithOptionalParameter

using System.Reflection;
using System.Reflection.Emit;

namespace ScrubJay.Generics;

public static partial class Anything
{
    public static bool CanEquate<T>()
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
        => AnythingEquateCache<T>.Equals is not null;

    public static bool Equals<T>(in T? instance, T? other)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        if (instance is null)
            return other is null;

        var equals = AnythingEquateCache<T>.Equals;
        if (equals is not null)
            return equals(in instance, other);

        if (!typeof(T).IsValueType)
            return ReferenceEquals(AsObject(in instance), AsObject(in other));

        return false;
    }


    internal static class AnythingEquateCache<T>
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        internal delegate bool AnythingEquals(in T instance, T? other);

        // ReSharper disable once MemberHidesStaticFromOuterClass
        new public static readonly AnythingEquals? Equals = CreateDelegate();

        private static AnythingEquals? CreateDelegate()
        {
            var type = typeof(T);

            MethodInfo? method = Reflect.FindInstanceMethod(type,
                nameof(IEquatable<>.Equals),
                typeof(bool),
                [type]);

            if (method is null)
                return null;

            var dynamicMethod = Reflect.CreateDynamicMethod<AnythingEquals>($"{type.Alias}_Equals_{type.Alias}");
            var generator = dynamicMethod.GetILGenerator();

            generator.Emit(OpCodes.Ldarg_0);
            generator.Emit(OpCodes.Ldarg_1);
            generator.Emit(OpCodes.Constrained, type);
            generator.Emit(OpCodes.Callvirt, method);
            generator.Emit(OpCodes.Ret);

            return dynamicMethod.CreateDelegate<AnythingEquals>();
        }
    }
}