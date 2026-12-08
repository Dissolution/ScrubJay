// ReSharper disable StaticMemberInGenericType
// ReSharper disable MethodOverloadWithOptionalParameter

using System.Reflection;
using System.Reflection.Emit;

namespace ScrubJay.Generics;

public static partial class Anything
{
    public static bool CanCompare<T>()
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
        => AnythingCompareCache<T>.CompareTo is not null;

    public static int CompareTo<T>(in T? instance, T? other)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        if (instance is null)
        {
            if (other is null)
                return 0;
            return -1;
        }

        var compareTo = AnythingCompareCache<T>.CompareTo;
        if (compareTo is not null)
            return compareTo(in instance, other);

        return 0;
    }


    internal static class AnythingCompareCache<T>
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        internal delegate int AnythingCompareTo(in T instance, T? other);
        
        public static readonly AnythingCompareTo? CompareTo = CreateDelegate();

        private static AnythingCompareTo? CreateDelegate()
        {
            var type = typeof(T);

            MethodInfo? method = Reflect.FindInstanceMethod(type,
                nameof(IComparable<>.CompareTo),
                typeof(int),
                [type]);

            if (method is null)
                return null;

            var dynamicMethod = Reflect.CreateDynamicMethod<AnythingCompareTo>($"{type.Alias}_CompareTo_{type.Alias}");
            var generator = dynamicMethod.GetILGenerator();

            generator.Emit(OpCodes.Ldarg_0);
            generator.Emit(OpCodes.Ldarg_1);
            generator.Emit(OpCodes.Constrained, type);
            generator.Emit(OpCodes.Callvirt, method);
            generator.Emit(OpCodes.Ret);

            return dynamicMethod.CreateDelegate<AnythingCompareTo>();
        }
    }
}