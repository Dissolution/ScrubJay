#pragma warning disable CA1716, CA1062

using ScrubJay.Errors.Arguments;
using ScrubJay.Errors.Exceptions;

namespace ScrubJay.Errors;

public static partial class Ex
{
    
    
    public static ArgException InvalidIndex(int index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        var message = CreateMessage($"Index {index} was not in [0, {available}).", additionalInfo);
        throw new ArgException(Argument.Capture(index, indexName), message);
    }

    public static ArgException InvalidIndex(Index index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        var message = CreateMessage($"Index {index} was not in [0, {available}).", additionalInfo);
        throw new ArgException(Argument.Capture(index, indexName), message);
    }

    public static ArgException InvalidInsertIndex(int index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        var message = CreateMessage($"Insertion Index {index} was not in [0, {available}].", additionalInfo);
        throw new ArgException(Argument.Capture(index, indexName), message);
    }

    public static ArgException InvalidInsertIndex(Index index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        var message = CreateMessage($"Insertion Index {index} was not in [0, {available}].", additionalInfo);
        throw new ArgException(Argument.Capture(index, indexName), message);
    }
}