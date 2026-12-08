// ReSharper disable StaticMemberInGenericType
// ReSharper disable MethodOverloadWithOptionalParameter

using System.Reflection;
using System.Reflection.Emit;

namespace ScrubJay.Generics;

public static partial class Anything
{
    [OverloadResolutionPriority(10)]
    public static int GetHashCode<T>(T? value)
    {
        if (value is null)
            return 0;
        return value.GetHashCode();
    }

#if NET9_0_OR_GREATER
    [OverloadResolutionPriority(5)]
    public static int GetHashCode<T>(T? value, Constrain.AllowsRefStruct<T> _ = default)
        where T : allows ref struct
    {
        if (value is null)
            return 0;

        if (!typeof(T).IsValueType)
            return AsObject(in value).GetHashCode();

        var getHashCode = AnythingGetHashCodeCache<T>.GetHashCode;
        if (getHashCode is not null)
            return getHashCode(in value);

        throw new InvalidOperationException($"Cannot get a HashCode for a {typeof(T).Alias}.");
    }
#endif


    internal static class AnythingGetHashCodeCache<T>
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        internal delegate int AnythingGetHashCode(in T value);

        new public static readonly AnythingGetHashCode? GetHashCode = CreateDelegate();

        private static AnythingGetHashCode? CreateDelegate()
        {
            var type = typeof(T);

            MethodInfo? method;

            if (type.IsByRefLike)
            {
                // if they override GetHashCode, we'll use it
                // BEWARE: Span<T> and ReadOnlySpan<T> both throw an exception if GetHashCode is called!
                method = Reflect.FindInstanceMethod(type, nameof(object.GetHashCode),
                    typeof(int), []);

                if (method is null)
                    return null;
            }
            else
            {
                // safely use object.GetHashCode
                method = Reflect.Object_GetHashCode;
            }

            var dynamicMethod = Reflect.CreateDynamicMethod<AnythingGetHashCode>($"{type.Alias}_GetHashCode");
            var generator = dynamicMethod.GetILGenerator();

            generator.Emit(OpCodes.Ldarg_0);
            generator.Emit(OpCodes.Constrained, type);
            generator.Emit(OpCodes.Callvirt, method);
            generator.Emit(OpCodes.Ret);

            return dynamicMethod.CreateDelegate<AnythingGetHashCode>();
        }
    }
}