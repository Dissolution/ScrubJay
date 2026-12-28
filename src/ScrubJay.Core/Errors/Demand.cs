using System.Dynamic;

namespace ScrubJay.Errors;

[PublicAPI]
public static partial class Demand
{
    public static dynamic DYN => new ExpandoObject();
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Index(int index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        if ((uint)index >= (uint)available)
            Throw.InvalidIndex(index, available, additionalInfo, indexName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Index(Index index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        int offset = index.GetOffset(available);
        if ((uint)offset >= (uint)available)
            Throw.InvalidIndex(index, available, additionalInfo, indexName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InsertIndex(int index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        if ((uint)index > (uint)available)
            Throw.InvalidInsertIndex(index, available, additionalInfo, indexName);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InsertIndex(Index index, int available,
        string? additionalInfo = null,
        [CallerArgumentExpression(nameof(index))]
        string? indexName = null)
    {
        int offset = index.GetOffset(available);
        if ((uint)offset > (uint)available)
            Throw.InvalidInsertIndex(index, available, additionalInfo, indexName);
    }
}