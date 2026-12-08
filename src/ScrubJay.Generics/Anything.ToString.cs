using System.Reflection;
using System.Reflection.Emit;
// ReSharper disable MethodOverloadWithOptionalParameter

namespace ScrubJay.Generics;

public static partial class Anything
{
    [OverloadResolutionPriority(10)]
    public static string? ToString<T>(T? value)
    {
        if (value is null)
            return null;
        return value.ToString();
    }

#if NET9_0_OR_GREATER
    [OverloadResolutionPriority(5)]
    public static string? ToString<T>(T? value, Constrain.AllowsRefStruct<T> _ = default)
        where T : allows ref struct
    {
        if (value is null)
            return null;

        if (!typeof(T).IsValueType)
            return AsObject(ref value).ToString();

        return AnythingToStringCache<T>.ToString(in value);
    }
#endif


    internal static class AnythingToStringCache<T>
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        public delegate string? AnythingToString(in T value);

        new public static readonly AnythingToString ToString = CreateDelegate();

        private static AnythingToString CreateDelegate()
        {
            var type = typeof(T);

            MethodInfo? method;

            if (type.IsByRefLike)
            {
                // ref structs have to override ToString directly to be called
                method = Reflect.FindInstanceMethod(type, "ToString", typeof(string), []);
                if (method is null)
                {
                    // From object.ToString:
                    // The default for an object is to return the fully qualified name of the class.
                    return static (in _) => typeof(T).ToString();
                }
            }
            else
            {
                method = Reflect.Object_ToString;
            }

            var dynamicMethod = Reflect.CreateDynamicMethod<AnythingToString>($"{type.Alias}_ToString");
            var generator = dynamicMethod.GetILGenerator();

            generator.Emit(OpCodes.Ldarg_0);
            generator.Emit(OpCodes.Constrained, type);
            generator.Emit(OpCodes.Callvirt, method);
            generator.Emit(OpCodes.Ret);

            return dynamicMethod.CreateDelegate<AnythingToString>();
        }
    }
}