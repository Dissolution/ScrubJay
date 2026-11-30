namespace ScrubJay.Text.Building;

[PublicAPI]
public sealed class TextBuilder : FluentTextBuilder<TextBuilder>
{
    protected internal override TextBuilder Self => this;

    public TextBuilder()
    {
    }

    public TextBuilder(int minCapacity) : base(minCapacity)
    {
    }
}