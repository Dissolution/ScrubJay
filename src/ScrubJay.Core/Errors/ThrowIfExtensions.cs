namespace ScrubJay.Errors;

[PublicAPI]
public static class ThrowIfExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T ThrowIfNull<T>(
        [AllowNull, NotNull] this T? argument,
        Constrain.IsClass<T> _ = default,
        [CallerArgumentExpression(nameof(argument))] string? argumentName = null)
    where T : class
    {
        if (argument is null)
            Throw.ArgNull(argument, argumentName);
        return argument;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T ThrowIfNull<T>(
        [AllowNull, NotNull] this Nullable<T> argument,
        Constrain.IsStruct<T> _ = default,
        [CallerArgumentExpression(nameof(argument))] string? argumentName = null)
        where T : struct
    {
        if (!argument.HasValue)
            Throw.ArgNull(argument, argumentName);
        return argument.GetValueOrDefault();
    }
}