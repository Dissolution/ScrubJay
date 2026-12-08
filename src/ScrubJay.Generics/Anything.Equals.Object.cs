// ReSharper disable StaticMemberInGenericType

// ReSharper disable MethodOverloadWithOptionalParameter

using System.Reflection;
using System.Reflection.Emit;

namespace ScrubJay.Generics;

public static partial class Anything
{
    [OverloadResolutionPriority(10)]
    public static bool Equals<T>(T? instance, object? other)
    {
        if (instance is null)
            return other is null;
        return instance.Equals(other);
    }

#if NET9_0_OR_GREATER

    [OverloadResolutionPriority(5)]
    public static bool Equals<T>(T? instance, object? other, Constrain.AllowsRefStruct<T> _ = default)
        where T : allows ref struct
    {
        if (instance is null)
            return other is null;

        if (!typeof(T).IsValueType)
            return AsObject(in instance).Equals(other);

        return AnythingEqualsObjectCache<T>.Equals(in instance, other);
    }
#endif


    internal static class AnythingEqualsObjectCache<T>
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        internal delegate bool AnythingEqualsObject(in T value, object? other);

        // ReSharper disable once MemberHidesStaticFromOuterClass
        new public static readonly AnythingEqualsObject Equals = CreateDelegate();

        private static AnythingEqualsObject CreateDelegate()
        {
            var type = typeof(T);

            MethodInfo? equalsObjectMethod;

            // ref structs have to have a manual override
            if (type.IsByRefLike)
            {
                equalsObjectMethod = Reflect.FindInstanceMethod(
                    type,
                    nameof(object.Equals),
                    typeof(bool),
                    [typeof(object)]);

                if (equalsObjectMethod is null)
                {
                    // by default, ref structs do not equal any object
                    return static (in _, _) => false;
                }
            }
            else
            {
                equalsObjectMethod = Reflect.Object_Equals_Object;
            }

            var dynamicMethod = Reflect.CreateDynamicMethod<AnythingEqualsObject>($"{type.Alias}_Equals_Object");
            var generator = dynamicMethod.GetILGenerator();

            generator.Emit(OpCodes.Ldarg_0);
            generator.Emit(OpCodes.Ldarg_1);
            generator.Emit(OpCodes.Constrained, type);
            generator.Emit(OpCodes.Callvirt, equalsObjectMethod);
            generator.Emit(OpCodes.Ret);

            return dynamicMethod.CreateDelegate<AnythingEqualsObject>();
        }
    }
}