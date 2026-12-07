namespace ScrubJay.Errors.Arguments;

[PublicAPI]
public readonly ref struct Argument<T>
#if NET9_0_OR_GREATER
    where T : allows ref struct
#endif
{
    public static implicit operator Argument(Argument<T> argument)
    {
        if (!Anything.TryBox(argument.Value, out var value))
        {
            value = Anything.ToString(argument.Value);
        }

        return new Argument(argument.Name, argument.Type, value);
    }

    public readonly string? Name;
    public readonly Type Type;
    public readonly T? Value;

    internal Argument(string? name, Type type, T? value)
    {
        Debug.Assert(type is not null);
        Name = name;
        Type = type;
        Value = value;
    }

    public void Deconstruct(out string? name, out Type type, out T? value)
    {
        name = Name;
        type = Type;
        value = Value;
    }

    public override string ToString()
    {
        return $"\"{Name}\": {Type.Alias} = {Anything.ToString(in Value)}";
    }
}