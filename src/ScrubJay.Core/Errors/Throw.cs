using ScrubJay.Errors.Arguments;
using ScrubJay.Errors.Exceptions;

namespace ScrubJay.Errors;

[PublicAPI]
[StackTraceHidden]
public static partial class Throw
{
    [DoesNotReturn]
    public static void ArgNull<T>(T? argument, [CallerArgumentExpression(nameof(argument))] string? argumentName = null)
    {
        throw new ArgException(Argument.Capture(argument, argumentName), "Argument was null.");
    }
    
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void InvalidIndex(int index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        throw Ex.InvalidIndex(index, available, additionalInfo, indexName);
    }

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void InvalidIndex(Index index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        throw Ex.InvalidIndex(index, available, additionalInfo, indexName);
    }

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void InvalidInsertIndex(int index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        throw Ex.InvalidInsertIndex(index, available, additionalInfo, indexName);
    }

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void InvalidInsertIndex(Index index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        throw Ex.InvalidInsertIndex(index, available, additionalInfo, indexName);
    }
}