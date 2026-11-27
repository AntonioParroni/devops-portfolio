using DevOpsPortfolio.App;

namespace DevOpsPortfolio.Tests;

public class EnvironmentConfigurationTests
{
    [Fact]
    public void Resolve_WhenValueIsNull_ReturnsDevelopment()
    {
        var result = EnvironmentConfiguration.Resolve(null);

        Assert.Equal("development", result);
    }

    [Theory]
    [InlineData("production", "production")]
    [InlineData("staging", "staging")]
    public void Resolve_WhenValueIsProvided_ReturnsExpectedValue(
        string input,
        string expected)
    {
        var result = EnvironmentConfiguration.Resolve(input);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Resolve_WhenValueIsBlank_ReturnsDevelopment(
        string input)
    {
        var result = EnvironmentConfiguration.Resolve(input);

        Assert.Equal("development", result);
    }
}