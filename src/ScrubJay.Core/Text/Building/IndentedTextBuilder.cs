namespace ScrubJay.Text.Building;

[PublicAPI]
public sealed class IndentedTextBuilder : FluentIndentedTextBuilder<IndentedTextBuilder>
{
    protected internal override IndentedTextBuilder Self => this;

    public IndentedTextBuilder()
    {
    }
}