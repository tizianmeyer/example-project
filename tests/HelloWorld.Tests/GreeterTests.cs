using HelloWorld.Core;

namespace HelloWorld.Tests;

public class GreeterTests
{
    [Fact]
    public void Greet_WithName_GreetsThatName()
    {
        Assert.Equal("Hello, Ada!", Greeter.Greet("Ada"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Greet_WithoutName_GreetsTheWorld(string? name)
    {
        Assert.Equal("Hello, Haslimann Aufzüge AG!", Greeter.Greet(name));
    }

    [Fact]
    public void Greet_TrimsWhitespaceAroundName()
    {
        Assert.Equal("Hello, Linus!", Greeter.Greet("  Linus  "));
    }

    [Fact]
    public void Greet_CutsOffVeryLongNames()
    {
        var longName = new string('x', Greeter.MaxNameLength + 20);

        var result = Greeter.Greet(longName);

        Assert.Equal($"Hello, {new string('x', Greeter.MaxNameLength)}!", result);
    }
}
