using System.Reflection;
using System.Reflection.Emit;

namespace ScrubJay.Generics;

public static partial class Anything
{
    public static bool CanTryFormat<T>()
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
        => AnythingTryFormatCache<T>.TryFormat is not null;

    public static bool TryFormat<T>(
        T? value,
        Span<char> destination,
        out int charsWritten,
        text format = default,
        IFormatProvider? provider = default)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        if (value is null)
        {
            charsWritten = 0;
            return true;
        }

        var tryFormat = AnythingTryFormatCache<T>.TryFormat;
        if (tryFormat is not null)
            return tryFormat(in value, destination, out charsWritten, format, provider);

        text txt;

        var toString = AnythingFormatCache<T>.Format;
        if (toString is not null)
        {
            txt = toString(in value, format.ToString(), provider);
        }
        else
        {
            txt = AnythingToStringCache<T>.ToString(in value);
        }

        if (txt.TryCopyTo(destination))
        {
            charsWritten = txt.Length;
            return true;
        }

        charsWritten = 0;
        return false;
    }


    internal static class AnythingTryFormatCache<T>
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        public delegate bool AnythingTryFormat(
            in T value,
            Span<char> destination,
            out int charsWritten,
            text format,
            IFormatProvider? provider);

        public static readonly AnythingTryFormat? TryFormat = CreateDelegate();

        private static AnythingTryFormat? CreateDelegate()
        {
            var type = typeof(T);

            MethodInfo? method = Reflect.FindInstanceMethod(type,
                "TryFormat",
                typeof(bool),
                [typeof(Span<char>), typeof(int).MakeByRefType(), typeof(text), typeof(IFormatProvider)]);

            if (method is null)
                return null;

            var dynamicMethod = Reflect.CreateDynamicMethod<AnythingTryFormat>($"{type.Alias}_TryFormat");
            var generator = dynamicMethod.GetILGenerator();

            generator.Emit(OpCodes.Ldarg_0);
            generator.Emit(OpCodes.Ldarg_1);
            generator.Emit(OpCodes.Ldarg_2);
            generator.Emit(OpCodes.Ldarg_3);
            generator.Emit(OpCodes.Ldarg, 4);
            generator.Emit(OpCodes.Constrained, type);
            generator.Emit(OpCodes.Callvirt, method);
            generator.Emit(OpCodes.Ret);

            return dynamicMethod.CreateDelegate<AnythingTryFormat>();
        }
    }
}