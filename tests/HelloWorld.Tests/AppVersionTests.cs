using HelloWorld.Core;

namespace HelloWorld.Tests;

public class AppVersionTests
{
    [Fact]
    public void Current_IsStampedIntoTheAssembly()
    {
        Assert.False(string.IsNullOrWhiteSpace(AppVersion.Current));
        Assert.NotEqual("unknown", AppVersion.Current);
    }
}
