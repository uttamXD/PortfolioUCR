using Portfolio.Web.Helpers;

namespace Portfolio.Tests;

public class SlugHelperTests
{
    [Fact]
    public void Turns_spaces_into_dashes()
    {
        var slug = SlugHelper.ToSlug("My First API");

        Assert.Equal("my-first-api", slug);
    }

    [Theory]
    [InlineData("  Hello World!  ", "hello-world")]
    [InlineData("BC -> .NET", "bc-net")]
    [InlineData("Already-a-slug", "already-a-slug")]
    public void Cleans_up_messy_titles(string input, string expected)
    {
        Assert.Equal(expected, SlugHelper.ToSlug(input));
    }
}
