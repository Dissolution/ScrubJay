namespace ScrubJay.Memory;

[PublicAPI]
public static class CursorDelegates
{
    public delegate bool ItemPredicate<in T>(T item)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    ;
    
    public delegate Option<int> ItemStepper<in T>(T item)
#if NET9_0_OR_GREATER
        where T : allows ref struct
#endif
    ;

    public delegate bool ItemsPredicate<T>(ReadOnlySpan<T> items);
    public delegate Option<int> ItemsStepper<T>(ReadOnlySpan<T> items);

    public delegate bool PNItemsPredicate<T>(ReadOnlySpan<T> prevItems, ReadOnlySpan<T> nextItems);
    public delegate Option<int> PNItemsStepper<T>(ReadOnlySpan<T> prevItems, ReadOnlySpan<T> nextItems);
}