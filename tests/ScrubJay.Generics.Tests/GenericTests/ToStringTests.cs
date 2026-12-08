namespace ScrubJay.Generics.Tests.GenericTests;

public class ToStringTests
{
    [Fact]
    public void RefStructsWork()
    {
        string? toString;
        string? genericToString;

        ReadOnlySpan<char> text = "TRJ";
        toString = text.ToString();
        genericToString = Anything.ToString(text);
        Assert.Equal(toString, genericToString);

        Span<byte> bytes = [1, 4, 7, 10, 13];
        toString = bytes.ToString();
        genericToString = Anything.ToString(bytes);
        Assert.Equal(toString, genericToString);

        DefaultInterpolatedStringHandler dish = $"Hello, {text}";
        toString = dish.ToString();
        genericToString = Anything.ToString(dish);
        Assert.Equal(toString, genericToString);

        FullTestRefStruct ftrf = new FullTestRefStruct(147, "TRJ");
        toString = ftrf.ToString();
        genericToString = Anything.ToString(ftrf);
        Assert.Equal(toString, genericToString);
    }
}