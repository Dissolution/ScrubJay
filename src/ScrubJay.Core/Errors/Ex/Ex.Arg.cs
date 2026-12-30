using ScrubJay.Errors.Arguments;
using ScrubJay.Errors.Exceptions;

namespace ScrubJay.Errors;

public static partial class Ex
{
    public static ArgException Arg<T>(
        T? argument,
        string? message = null,
        Exception? innerException = null,
        [CallerArgumentExpression(nameof(argument))]
        string? argumentName = null)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    {
        var arg = Argument.Capture(argument, argumentName);
        message ??= "Argument was invalid.";
        return new ArgException(arg, message, innerException);
    }


    [StackTraceHidden]
    [DebuggerHidden]
    public static ArgumentNullException ArgNull<T>(
        T? argument,
        [CallerArgumentExpression(nameof(argument))]
        string? argumentName = null)
    {
        var message = $"Argument '{argumentName}':{TypeAlias.For(argument)} was null.";
        return new ArgumentNullException(argumentName, message);
    }
}