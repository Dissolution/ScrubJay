namespace ScrubJay.Delegates;

[PublicAPI]
public delegate void ReadOnlySpanAction<T>(ReadOnlySpan<T> span);