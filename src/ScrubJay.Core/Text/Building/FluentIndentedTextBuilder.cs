namespace ScrubJay.Text.Building;

[PublicAPI]
public abstract class FluentIndentedTextBuilder<B> : FluentTextBuilder<B>
    where B : FluentIndentedTextBuilder<B>, new()
{
    public bool IndentAwareWrites { get; set; } = true;

    protected FluentIndentedTextBuilder()
    {
    }

    protected FluentIndentedTextBuilder(int minCapacity) : base(minCapacity)
    {
    }

    public override void Write(char ch)
    {
        base.Write(ch);
    }

    public override void Write(string? str)
    {
        base.Write(str);
    }

    public override void Write(text txt)
    {
        base.Write(txt);
    }

    public override void Write<T>(T? value) where T : default
    {
        base.Write(value);
    }

    public override void Write<T>(T? value, Constrain.AllowsRefStruct<T> _ = default) where T : default
    {
        base.Write(value, _);
    }

    public override void WriteFormatted<T>(T? value, string? format, IFormatProvider? provider) where T : default
    {
        base.WriteFormatted(value, format, provider);
    }

    public B Indent()
    {
        throw Ex.NotImplemented();
    }

    public B Dedent()
    {
        throw Ex.NotImplemented();
    }

    public B Indented(Action<B>? indentedBuild)
    {
        throw Ex.NotImplemented();
    }
}