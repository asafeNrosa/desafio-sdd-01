using PasswordGenerator.Api.Services;

namespace PasswordGenerator.Tests.UnitTests;

public class PasswordGeneratorTests
{
    private readonly PasswordGenerator.Api.Services.PasswordGenerator _generator = new();

    [Fact]
    public void GenerateWithoutLengthReturnsCa01Password()
    {
        var password = _generator.Generate();

        Assert.Equal(16, password.Length);
        Assert.DoesNotContain(password, char.IsWhiteSpace);
        Assert.Contains(password, char.IsUpper);
        Assert.Contains(password, char.IsLower);
        Assert.Contains(password, char.IsDigit);
        Assert.Contains(password, character => "!@#$%^&*()-_=+[]{};:,.?".Contains(character));
    }

    [Fact]
    public void GenerateWith32LengthReturnsExactly32Characters()
    {
        var password = _generator.Generate(32);

        Assert.Equal(32, password.Length);
    }

    [Theory]
    [InlineData(15)]
    [InlineData(65)]
    public void GenerateRejectsLengthOutsideAllowedRange(int length)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _generator.Generate(length));
    }

    [Theory]
    [InlineData(16)]
    [InlineData(64)]
    public void GenerateSupportsBoundaryLengths(int length)
    {
        var password = _generator.Generate(length);

        Assert.Equal(length, password.Length);
    }
}
