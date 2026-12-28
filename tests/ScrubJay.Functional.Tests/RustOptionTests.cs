using static ScrubJay.Functional.Rust.RustOption;
using ScrubJay.Functional.Rust;

namespace ScrubJay.Functional.Tests;

public class OptionTests
{
    [Fact]
    public void IsSomeExamples()
    {
        RustOption<int> x = Some(2);
        Assert.True(x.IsSome());

        RustOption<int> y = None<int>();
        Assert.False(y.IsSome());
    }
}