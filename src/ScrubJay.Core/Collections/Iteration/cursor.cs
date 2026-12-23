namespace ScrubJay.Collections.Iteration;

public interface IForwardCursor<T>
    where T : allows ref struct
{
    bool AtEndOfSequence { get; }

    bool TrySkipNext();
    bool TryReadNext([MaybeNullWhen(false)] out T value);
    bool TryPeekNext([MaybeNullWhen(false)] out T value);
}

public interface IBackwardCursor<T>
    where T : allows ref struct
{
    bool AtStartOfSequence { get; }

    bool TrySkipPrevious();
    bool TryReadPrevious([MaybeNullWhen(false)] out T value);
    bool TryPeekPrevious([MaybeNullWhen(false)] out T value);
}