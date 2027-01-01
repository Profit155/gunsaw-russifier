using GunsawRusFonts;
using Xunit;

public class FontPathTests
{
    [Fact]
    public void AsciiPath_IsKeptAsIs()
    {
        Assert.Equal(@"C:\Games\Gunsaw\fonts\A.ttf",
            FontPath.ForNative(@"C:\Games\Gunsaw\fonts\A.ttf", @"C:\Games\Gunsaw"));
    }

    [Theory]
    [InlineData(@"C:\Игры\Gunsaw")]
    [InlineData(@"C:\Игры\Gunsaw\")]
    public void CyrillicPath_BecomesRelativeToGameRoot(string root)
    {
        Assert.Equal("fonts/A.ttf", FontPath.ForNative(@"C:\Игры\Gunsaw\fonts\A.ttf", root));
    }

    [Fact]
    public void CyrillicPath_OutsideGameRoot_IsKeptAsIs()
    {
        Assert.Equal(@"C:\Игры\Gunsaw2\A.ttf", FontPath.ForNative(@"C:\Игры\Gunsaw2\A.ttf", @"C:\Игры\Gunsaw"));
    }
}
