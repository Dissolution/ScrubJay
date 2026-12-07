namespace ScrubJay.Delegates;

[PublicAPI]
public delegate void SpanAction<T>(Span<T> span);