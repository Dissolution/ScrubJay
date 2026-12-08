namespace ScrubJay.Errors;

public static partial class Ex
{
    [StackTraceHidden]
    public static InvalidOperationException InvalidOperation(
        string? message = null,
        Exception? innerException = null)
    {
        return new InvalidOperationException(message, innerException);
    }
}