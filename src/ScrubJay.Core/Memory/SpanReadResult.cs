using ScrubJay.Enums;
using ScrubJay.Text.Building;

namespace ScrubJay.Memory;

[PublicAPI]
[StructLayout(LayoutKind.Auto)]
public readonly ref struct SpanReadResult<T>
{
    [Flags]
    internal enum ResultFlags : byte
    {
        None = 0,
        Ok = 1 << 0,
        Error = 1 << 1,
        Cancelled = 1 << 2,

        StartOfSequence = 1 << 4,
        EndOfSequence = 1 << 5,
        PredicateExit = 1 << 6,
    }

    public static SpanReadResult<T> Error(bool atStart = false, bool atEnd = false)
    {
        ResultFlags flags = ResultFlags.Error;
        if (atStart)
            flags.AddFlag(ResultFlags.StartOfSequence);
        if (atEnd)
            flags.AddFlag(ResultFlags.EndOfSequence);
        return new([], flags);
    }

    public static SpanReadResult<T> Cancel(bool atStart = false, bool atEnd = false)
    {
        ResultFlags flags = ResultFlags.Error | ResultFlags.Cancelled;
        if (atStart)
            flags.AddFlag(ResultFlags.StartOfSequence);
        if (atEnd)
            flags.AddFlag(ResultFlags.EndOfSequence);
        return new([], flags);
    }

    public static SpanReadResult<T> Okay(ReadOnlySpan<T> items, bool atStart = false, bool atEnd = false)
    {
        ResultFlags flags = ResultFlags.Ok;
        if (atStart)
            flags.AddFlag(ResultFlags.StartOfSequence);
        if (atEnd)
            flags.AddFlag(ResultFlags.EndOfSequence);
        return new(items, flags);
    }


    private readonly ReadOnlySpan<T> _items;
    private readonly ResultFlags _flags;

    public bool AtEndOfSequence => _flags.HasFlags(ResultFlags.EndOfSequence);
    public bool IsError => _flags.HasFlags(ResultFlags.Error);
    public bool WasCancelled => _flags.HasFlags(ResultFlags.Cancelled);

    internal SpanReadResult(ReadOnlySpan<T> items, ResultFlags resultFlags)
    {
        _items = items;
        _flags = resultFlags;
    }

    public bool IsOk(out ReadOnlySpan<T> items)
    {
        items = _items;
        return _flags.HasFlags(ResultFlags.Ok);
    }

    public override string ToString()
    {
        if (_flags.HasFlags(ResultFlags.Cancelled))
        {
            return nameof(ResultFlags.Cancelled);
        }
        if (_flags.HasFlags(ResultFlags.Error))
        {
            return nameof(ResultFlags.Error);
        }
        if (_flags.HasFlags(ResultFlags.Ok))
        {
            return TextBuilder.Rent
                .Append($"OK: {_items.Length}x {typeof(T).Alias}[")
                .Delimit(", ", _items, TB.Write)
                .Append(']')
                .ToStringAndDispose();
        }
        return nameof(ResultFlags.None);
    }
}