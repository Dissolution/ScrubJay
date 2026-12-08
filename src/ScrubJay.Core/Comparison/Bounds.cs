using ScrubJay.Enums;
using ScrubJay.Text;
using ScrubJay.Text.Building;

namespace ScrubJay.Comparison;

public static class Bounds
{
  
}

#pragma warning disable CA1069
[Flags]
internal enum BoundsOptions : byte
{
    None = 0,
    HasMin = 1 << 0,
    MinIsInclusive = 0,
    MinIsExclusive = 1 << 1,
    HasMax = 1 << 2,
    MaxIsInclusive = 1 << 3,
    MaxIsExclusive = 0,
}
#pragma warning enable CA1069

[StructLayout(LayoutKind.Auto)]
public readonly struct Bounds<T> :
    IEqualityOperators<Bounds<T>, Bounds<T>, bool>,
    IEquatable<Bounds<T>>
    where T : IComparable<T>
{
    public static implicit operator Bounds<T>(ValueTuple<T, T> tuple)
        => new(BoundsOptions.HasMin | BoundsOptions.HasMax | BoundsOptions.MinIsExclusive | BoundsOptions.MaxIsExclusive,
            tuple.Item1, tuple.Item2);

    public static implicit operator Bounds<T>(Tuple<T, T> tuple)
        => new(BoundsOptions.HasMin | BoundsOptions.HasMax | BoundsOptions.MinIsExclusive | BoundsOptions.MaxIsExclusive,
            tuple.Item1, tuple.Item2);

    public static bool operator ==(Bounds<T> left, Bounds<T> right) => left.Equals(right);
    public static bool operator !=(Bounds<T> left, Bounds<T> right) => !left.Equals(right);

    public static readonly Bounds<T> All;

    public static Bounds<T> StartAt(T minimum, bool minInclusive = true)
    {
        BoundsOptions options = BoundsOptions.HasMin;
        options |= minInclusive ? BoundsOptions.MinIsInclusive : BoundsOptions.MinIsExclusive;
        return new(options, minimum, default!);
    }

    public static Bounds<T> EndAt(T maximum, bool maxInclusive = false)
    {
        BoundsOptions options = BoundsOptions.HasMax;
        options |= maxInclusive ? BoundsOptions.MaxIsInclusive : BoundsOptions.MaxIsExclusive;
        return new(options, default!, maximum);
    }

    public static Bounds<T> Create(T minimum, T maximum, bool minInclusive = true, bool maxInclusive = false)
    {
        BoundsOptions options = BoundsOptions.HasMin | BoundsOptions.HasMax;
        options |= minInclusive ? BoundsOptions.MinIsInclusive : BoundsOptions.MinIsExclusive;
        options |= maxInclusive ? BoundsOptions.MaxIsInclusive : BoundsOptions.MaxIsExclusive;
        return new(options, minimum, maximum);
    }

    internal readonly BoundsOptions Options;
    public readonly T Minimum;
    public readonly T Maximum;

    public bool HasMinimum => Options.HasFlags(BoundsOptions.HasMin);
    public bool MinimumIsInclusive => !Options.HasFlags(BoundsOptions.MinIsExclusive);
    public bool MinimumIsExclusive => Options.HasFlags(BoundsOptions.MinIsExclusive);

    public bool HasMaximum => Options.HasFlags(BoundsOptions.HasMax);
    public bool MaximumIsInclusive => Options.HasFlags(BoundsOptions.MaxIsInclusive);
    public bool MaximumIsExclusive => !Options.HasFlags(BoundsOptions.MaxIsInclusive);

    private Bounds(BoundsOptions options, T minimum, T maximum)
    {
        Options = options;
        Minimum = minimum;
        Maximum = maximum;
    }

    public bool Contains(T value)
    {
        if (Options.HasFlags(BoundsOptions.HasMin))
        {
            int c = Comparer<T>.Default.Compare(value, Minimum);
            if (Options.HasFlags(BoundsOptions.MinIsExclusive))
            {
                if (c <= 0)
                    return false;
            }
            else
            {
                if (c < 0)
                    return false;
            }
        }

        if (Options.HasFlags(BoundsOptions.HasMax))
        {
            int c = Comparer<T>.Default.Compare(value, Maximum);
            if (Options.HasFlags(BoundsOptions.MaxIsInclusive))
            {
                if (c > 0)
                    return false;
            }
            else
            {
                if (c >= 0)
                    return false;
            }
        }

        return true;
    }

    public override bool Equals([NotNullWhen(true)] object? obj)
        => obj is Bounds<T> bounds && Equals(bounds);

    public bool Equals(Bounds<T> other)
    {
        return other.Options == this.Options
            && Comparer<T>.Default.Compare(other.Minimum, Minimum) == 0
            && Comparer<T>.Default.Compare(other.Maximum, Maximum) == 0;
    }

    public override int GetHashCode() => HashCode.Combine(Options, Minimum, Maximum);

    public override string ToString()
    {
        using var builder = TextBuilder.New;

        if (HasMinimum)
        {
            if (MinimumIsInclusive)
            {
                builder.Write('[');
            }
            else
            {
                builder.Write('(');
            }
            builder.Write(Minimum);
        }

        builder.Write("..");

        if (HasMaximum)
        {
            builder.Write(Maximum);
            if (MaximumIsExclusive)
            {
                builder.Write(')');
            }
            else
            {
                builder.Write(']');
            }
        }

        return builder.ToString();
    }
}