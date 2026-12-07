namespace ScrubJay.Errors;

[PublicAPI]
public static partial class Ensure
{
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