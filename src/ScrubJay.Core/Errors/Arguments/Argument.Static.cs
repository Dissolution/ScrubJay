using ScrubJay.Comparison;

namespace ScrubJay.Errors.Arguments;

public partial class Argument
{
    public static bool operator ==(Argument? left, Argument? right) => Relate.Equate(left, right);
    public static bool operator !=(Argument? left, Argument? right) => !Relate.Equate(left, right);

    public static Argument<T> Capture<T>(
        T? argument,
        [CallerArgumentExpression(nameof(argument))]
        string? argumentName = null)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
        => new Argument<T>(argumentName, Anything.GetType<T>(argument), argument);

    public static Argument<T> Create<T>(string? name, Type? type, T? value)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
        => new Argument<T>(name, type ?? Anything.GetType<T>(value), value);

    public static Argument<T> Create<T>(string? name, T? value)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
        => new Argument<T>(name, Anything.GetType<T>(value), value);
}