// ReSharper disable StaticMemberInGenericType
// ReSharper disable MethodOverloadWithOptionalParameter

using System.Reflection.Emit;

namespace ScrubJay.Generics;

public static partial class Anything
{
    [OverloadResolutionPriority(10)]
    public static Type GetType<T>(T? value)
    {
        if (value is null)
            return typeof(T);
        return value.GetType();
    }

#if NET9_0_OR_GREATER

    [OverloadResolutionPriority(5)]
    public static Type GetType<T>(T? value, Constrain.AllowsRefStruct<T> _ = default)
        where T : allows ref struct
    {
        if (value is null)
            return typeof(T);

        if (!typeof(T).IsValueType)
            return AsObject(in value).GetType();

        return AnythingGetTypeCache<T>.GetType(in value);
    }
#endif


    internal static class AnythingGetTypeCache<T>
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        internal delegate Type AnythingGetType(in T value);

        new public static readonly AnythingGetType GetType = CreateDelegate();

        private static AnythingGetType CreateDelegate()
        {
            var type = typeof(T);

            // some types are already basic
            if (type.IsValueType || type.IsByRefLike || type.IsByRef || type.IsPointer)
            {
                return (in _) => type;
            }

            // An instance of T may be more or less specific than T, so we have to call GetType

            var dynamicMethod = Reflect.CreateDynamicMethod<AnythingGetType>($"{type.Alias}_GetType");
            var generator = dynamicMethod.GetILGenerator();

            generator.Emit(OpCodes.Ldarg_0);
            generator.Emit(OpCodes.Constrained, type);
            generator.Emit(OpCodes.Callvirt, Reflect.Object_GetType);
            generator.Emit(OpCodes.Ret);

            return dynamicMethod.CreateDelegate<AnythingGetType>();
        }
    }
}