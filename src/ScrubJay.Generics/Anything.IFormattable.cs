// ReSharper disable MethodOverloadWithOptionalParameter

using System.Reflection;
using System.Reflection.Emit;

namespace ScrubJay.Generics;

public static partial class Anything
{
    public static bool CanFormat<T>()
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
        => AnythingFormatCache<T>.Format is not null;

    [return: NotNullIfNotNull(nameof(value))]
    public static string? Format<T>(
        T? value,
        string? format = default,
        IFormatProvider? provider = default)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        if (value is null)
            return null;

        var toString = AnythingFormatCache<T>.Format;
        if (toString is not null)
            return toString(in value, format, provider);

        return AnythingToStringCache<T>.ToString(in value) ?? "";
    }


    internal static class AnythingFormatCache<T>
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        public delegate string AnythingFormat(in T value, string? format, IFormatProvider? provider);

        public static readonly AnythingFormat? Format = CreateDelegate();

        private static AnythingFormat? CreateDelegate()
        {
            var type = typeof(T);

            MethodInfo? method = Reflect.FindInstanceMethod(type,
                nameof(IFormattable.ToString),
                typeof(string),
                [typeof(string), typeof(IFormatProvider)]);

            if (method is null)
                return null;

            var dynamicMethod = Reflect.CreateDynamicMethod<AnythingFormat>($"{type.Alias}_Format");
            var generator = dynamicMethod.GetILGenerator();

            generator.Emit(OpCodes.Ldarg_0); // value: in T
            generator.Emit(OpCodes.Ldarg_1); // format: string?
            generator.Emit(OpCodes.Ldarg_2); // provider: IFormatProvider?
            generator.Emit(OpCodes.Constrained, type);
            generator.Emit(OpCodes.Callvirt, method);
            generator.Emit(OpCodes.Ret);

            return dynamicMethod.CreateDelegate<AnythingFormat>();
        }
    }
}