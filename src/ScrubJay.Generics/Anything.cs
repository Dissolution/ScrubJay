namespace ScrubJay.Generics;

/// <summary>
/// A helper class for working with <i>any</i> <c>T</c> instance, including ones with the <c>allows ref struct</c> anti-constraint.
/// </summary>
[PublicAPI]
public static partial class Anything
{
}

[PublicAPI]
public readonly ref struct Anything<T> :
    IEquatable<T>,
    IComparable<T>,
#if NET6_0_OR_GREATER
    ISpanFormattable,
#endif
    IFormattable
#if NET9_0_OR_GREATER
    where T : allows ref struct
#endif
{
    public static implicit operator Anything<T>(T? value) => new(value);
    public static bool operator ==(Anything<T> left, T? right) => left.Equals(right);
    public static bool operator !=(Anything<T> left, T? right) => !left.Equals(right);
    public static bool operator >(Anything<T> left, T right) => left.CompareTo(right) > 0;
    public static bool operator >=(Anything<T> left, T right) => left.CompareTo(right) >= 0;
    public static bool operator <(Anything<T> left, T right) => left.CompareTo(right) < 0;
    public static bool operator <=(Anything<T> left, T right) => left.CompareTo(right) <= 0;
    private readonly T? _value;

    public Anything(T? value)
    {
        _value = value;
    }

    public int CompareTo(T? other)
        => Anything.CompareTo<T>(_value, other);

    public bool Equals(T? other)
        => Anything.Equals<T>(_value, other);

    public override bool Equals([NotNullWhen(true)] object? obj)
        => Anything.Equals<T>(_value, obj);

    public override int GetHashCode()
        => Anything.GetHashCode<T>(_value);

    public override string ToString()
        => Anything.ToString<T>(_value) ?? "";

    public string ToString(string? format, IFormatProvider? formatProvider)
        => Anything.Format<T>(_value, format, formatProvider) ?? "";

    public bool TryFormat(Span<char> destination, out int charsWritten, text format, IFormatProvider? provider)
        => Anything.TryFormat<T>(_value, destination, out charsWritten, format, provider);
}