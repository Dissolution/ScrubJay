using ScrubJay.Errors.Arguments;
using ScrubJay.Errors.Exceptions;

namespace ScrubJay.Errors;

[PublicAPI]
public static partial class Ensure
{
    public static T Predicate<T>(
        T argument,
        Func<T, bool> predicate,
        string? message = null,
        [CallerArgumentExpression(nameof(argument))]
        string? argumentName = null)
        where T : allows ref struct
    {
        if (predicate(argument))
            return argument;

        var arg = Argument.Capture(argument, argumentName);
        throw new ArgException(arg, message);
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Index(int index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        if ((uint)index >= (uint)available)
            Throw.InvalidIndex(index, available, additionalInfo, indexName);
        return index;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Index(Index index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        int offset = index.GetOffset(available);
        if ((uint)offset >= (uint)available)
            Throw.InvalidIndex(index, available, additionalInfo, indexName);
        return offset;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int InsertIndex(int index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        if ((uint)index > (uint)available)
            Throw.InvalidInsertIndex(index, available, additionalInfo, indexName);
        return index;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int InsertIndex(Index index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        int offset = index.GetOffset(available);
        if ((uint)offset > (uint)available)
            Throw.InvalidInsertIndex(index, available, additionalInfo, indexName);
        return offset;
    }
}