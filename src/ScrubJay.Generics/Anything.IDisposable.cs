// ReSharper disable MethodOverloadWithOptionalParameter

using System.Reflection;
using System.Reflection.Emit;

namespace ScrubJay.Generics;

public static partial class Anything
{
    public static void Dispose<T>(ref T? value)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        if (value is null)
            return;

        AnythingDisposeCache<T>.Dispose?.Invoke(ref value);
    }


    internal static class AnythingDisposeCache<T>
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        public delegate void AnythingDispose(ref T value);

        public static readonly AnythingDispose? Dispose = CreateDelegate();

        private static AnythingDispose? CreateDelegate()
        {
            var type = typeof(T);

            MethodInfo? method = Reflect.FindInstanceMethod(type, nameof(IDisposable.Dispose), typeof(void), []);

            if (method is null)
                return null;

            var dynamicMethod = Reflect.CreateDynamicMethod<AnythingDispose>($"{type.Alias}_Dispose");
            var generator = dynamicMethod.GetILGenerator();

            generator.Emit(OpCodes.Ldarg_0);
            generator.Emit(OpCodes.Constrained, type);
            generator.Emit(OpCodes.Callvirt, method);
            generator.Emit(OpCodes.Ret);

            return dynamicMethod.CreateDelegate<AnythingDispose>();
        }
    }
}