namespace ScrubJay.Errors;

public static partial class Ex
{
    [StackTraceHidden]
    public static InvalidOperationException Operation(
        string? message = null,
        Exception? innerException = null)
    {
        return new InvalidOperationException(message, innerException);
    }
}