using ScrubJay.Comparison;
using ScrubJay.Text;

namespace ScrubJay.Errors.Arguments;

[PublicAPI]
public sealed partial class Argument :
    IEqualityOperators<Argument, Argument, bool>,
    IEquatable<Argument>,
    ISpanFormattable,
    IFormattable
{
    public string? Name { get; init; }
    public Type? Type { get; init; }
    public object? Value { get; init; }

    public Argument()
    {
    }

    public Argument(string? name, Type? type, object? value)
    {
        Name = name;
        Type = type;
        Value = value;
    }

    public void Deconstruct(out string? name, out Type? type, out object? value)
    {
        name = Name;
        type = Type;
        value = Value;
    }

    public bool Equals(Argument? other)
    {
        return other is not null
            && Relate.Equate(Name, other.Name)
            && Relate.Equate(Type, other.Type)
            && Relate.Equate(Value, other.Value);
    }

    public override bool Equals([NotNullWhen(true)] object? obj)
        => obj is Argument argument && Equals(argument);

    public override int GetHashCode() => HashCode.Combine(Name, Type, Value);

    public bool TryFormat(Span<char> destination, out int charsWritten, text format, IFormatProvider? provider)
    {
        return new TryFormatter(destination)
        {
            '"',
            Name,
            "\": ",
            Type.Alias,
            " = ",
            (Value, format.AsString(), provider),
        }.GetResult(out charsWritten);
    }

    public string ToString(string? format, IFormatProvider? provider = null)
    {
        using Interpolator builder = new();
        builder.Write('"');
        builder.Write(Name);
        builder.Write("\": ");
        builder.Write(Type.Alias);
        builder.Write(" = ");
        builder.Format(Value, format, provider);
        return builder.ToString();
    }

    public override string ToString()
    {
        return $"\"{Name}\": {Type.Alias} = {Value}";
    }
}