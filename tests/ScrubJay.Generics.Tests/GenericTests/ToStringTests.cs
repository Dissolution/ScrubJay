using ScrubJay.Testing.OldThings.Empty;
using ScrubJay.Testing.Things;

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

    public static TheoryData<object?> ObjectData { get; } = new(TestObjects.Objects);
    public static TheoryData<string?> StringData { get; } = new(TestStrings.Pangrams);
    public static TheoryData<char> CharData { get; } = new(TestCharacters.Ascii.ALL);

    [Theory]
    [MemberData(nameof(ObjectData))]
    public void ObjectWorks(object? obj)
    {
        string? toString = obj?.ToString();
        string? anyToString = Anything.ToString(obj);
        if (obj is null)
        {
            Assert.Null(toString);
            Assert.Null(anyToString);
        }
        else
        {
            Assert.Equal(toString, anyToString);
        }
    }

    [Theory]
    [MemberData(nameof(StringData))]
    public void StringWorks(string? str)
    {
        string? anyToString = Anything.ToString<string>(str);
        if (str is null)
        {
            Assert.Null(anyToString);
        }
        else
        {
            Assert.Equal(str, anyToString);
        }
    }

    [Theory]
    [MemberData(nameof(CharData))]
    public void CharWorks(char ch)
    {
        string? anyToString = Anything.ToString<char>(ch);
        Assert.NotNull(anyToString);
        Assert.Equal(1, anyToString.Length);
        Assert.Equal(ch, anyToString[0]);
    }


    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(int.MaxValue)]
    public void IntWorks(int i32)
    {
        string? toString = i32.ToString();
        string? anyToString = Anything.ToString<int>(i32);
        Assert.Equal(toString, anyToString);
    }

#region Empty Tests

#if NET9_0_OR_GREATER
    [Fact]
    public void EmptyRefStructThingWorks()
    {
        EmptyRefStructThing thing = new();
        string? anyToString = Anything.ToString(thing);
        Assert.NotNull(anyToString);
    }

    [Fact]
    public void EmptyReadonlyRefStructThingWorks()
    {
        EmptyReadonlyRefStructThing thing = new();
        string? anyToString = Anything.ToString(thing);
        Assert.NotNull(anyToString);
    }
#endif

    [Fact]
    public void EmptyStructThingWorks()
    {
        EmptyStructThing thing = new();
        string? toString = thing.ToString();
        string? anyToString = Anything.ToString(thing);
        Assert.NotNull(anyToString);
        Assert.Equal(toString, anyToString);
    }

    [Fact]
    public void EmptyReadonlyStructThingWorks()
    {
        EmptyReadonlyStructThing thing = new();
        string? toString = thing.ToString();
        string? anyToString = Anything.ToString(thing);
        Assert.NotNull(anyToString);
        Assert.Equal(toString, anyToString);
    }

    [Fact]
    public void EmptyRecordStructThingWorks()
    {
        EmptyRecordStructThing thing = new();
        string? toString = thing.ToString();
        string? anyToString = Anything.ToString(thing);
        Assert.NotNull(anyToString);
        Assert.Equal(toString, anyToString);
    }

    [Fact]
    public void EmptyReadonlyRecordStructThingWorks()
    {
        EmptyReadonlyRecordStructThing thing = new();
        string? toString = thing.ToString();
        string? anyToString = Anything.ToString(thing);
        Assert.NotNull(anyToString);
        Assert.Equal(toString, anyToString);
    }

    [Fact]
    public void EmptyClassThingWorks()
    {
        EmptyClassThing thing = new();
        string? toString = thing.ToString();
        string? anyToString = Anything.ToString(thing);
        Assert.NotNull(anyToString);
        Assert.Equal(toString, anyToString);
    }

    [Fact]
    public void EmptySealedClassThingWorks()
    {
        EmptySealedClassThing thing = new();
        string? toString = thing.ToString();
        string? anyToString = Anything.ToString(thing);
        Assert.NotNull(anyToString);
        Assert.Equal(toString, anyToString);
    }

    [Fact]
    public void EmptyClassSuperThingWorks()
    {
        EmptyClassSuperThing thing = new();
        string? toString = thing.ToString();
        string? anyToString = Anything.ToString(thing);
        Assert.NotNull(anyToString);
        Assert.Equal(toString, anyToString);
    }

    [Fact]
    public void EmptySealedClassSuperThingWorks()
    {
        EmptySealedClassSuperThing thing = new();
        string? toString = thing.ToString();
        string? anyToString = Anything.ToString(thing);
        Assert.NotNull(anyToString);
        Assert.Equal(toString, anyToString);
    }

    [Fact]
    public void EmptyRecordClassThingWorks()
    {
        EmptyRecordClassThing thing = new();
        string? toString = thing.ToString();
        string? anyToString = Anything.ToString(thing);
        Assert.NotNull(anyToString);
        Assert.Equal(toString, anyToString);
    }

    [Fact]
    public void EmptySealedRecordClassThingWorks()
    {
        EmptySealedRecordClassThing thing = new();
        string? toString = thing.ToString();
        string? anyToString = Anything.ToString(thing);
        Assert.NotNull(anyToString);
        Assert.Equal(toString, anyToString);
    }

    [Fact]
    public void EmptyRecordClassSuperThingWorks()
    {
        EmptyRecordClassSuperThing thing = new();
        string? toString = thing.ToString();
        string? anyToString = Anything.ToString(thing);
        Assert.NotNull(anyToString);
        Assert.Equal(toString, anyToString);
    }

    [Fact]
    public void EmptyRecordSealedClassSuperThingWorks()
    {
        EmptyRecordSealedClassSuperThing thing = new();
        string? toString = thing.ToString();
        string? anyToString = Anything.ToString(thing);
        Assert.NotNull(anyToString);
        Assert.Equal(toString, anyToString);
    }

#endregion
}