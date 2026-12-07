namespace ScrubJay.Errors;

[PublicAPI]
public static partial class Validate
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<int, Exception> Index(int index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        if ((uint)index >= (uint)available)
            return Ex.InvalidIndex(index, available, additionalInfo, indexName);
        return index;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<Index, Exception> Index(Index index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        int offset = index.GetOffset(available);
        if ((uint)offset >= (uint)available)
            return Ex.InvalidIndex(index, available, additionalInfo, indexName);
        return index;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<int, Exception> InsertIndex(int index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        if ((uint)index > (uint)available)
            return Ex.InvalidInsertIndex(index, available, additionalInfo, indexName);
        return index;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<Index, Exception> InsertIndex(Index index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        int offset = index.GetOffset(available);
        if ((uint)offset > (uint)available)
            return Ex.InvalidInsertIndex(index, available, additionalInfo, indexName);
        return index;
    }
}