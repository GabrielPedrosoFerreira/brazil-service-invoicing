using NfseIssuer.Domain.Taxpayers;

namespace NfseIssuer.Domain.Tests.Taxpayers;

public sealed class CnpjTests
{
    [Theory]
    [InlineData("11.222.333/0001-81", "11222333000181")]
    [InlineData("11222333000181", "11222333000181")]
    [InlineData("12.ABC.345/01DE-35", "12ABC34501DE35")]
    [InlineData("12abc34501de35", "12ABC34501DE35")]
    public void TryParse_WithValidCnpj_ReturnsNormalizedValue(string input, string expectedValue)
    {
        var parsed = Cnpj.TryParse(input, out var cnpj);

        Assert.True(parsed);
        Assert.Equal(expectedValue, cnpj!.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("11.222.333/0001-82")]
    [InlineData("12.ABC.345/01DE-36")]
    [InlineData("1122233300018")]
    [InlineData("112223330001811")]
    [InlineData("11222333000A81")]
    [InlineData("12ABC34501DEAB")]
    [InlineData("00000000000000")]
    [InlineData("11.222.333#0001-81")]
    public void TryParse_WithInvalidCnpj_ReturnsFalse(string? input)
    {
        var parsed = Cnpj.TryParse(input, out var cnpj);

        Assert.False(parsed);
        Assert.Null(cnpj);
    }

    [Fact]
    public void Formatted_ReturnsStandardMask()
    {
        var cnpj = Cnpj.Parse("12abc34501de35");

        Assert.Equal("12.ABC.345/01DE-35", cnpj.Formatted);
        Assert.Equal(cnpj.Formatted, cnpj.ToString());
    }

    [Fact]
    public void Parse_WithInvalidCnpj_ThrowsFormatException()
    {
        Assert.Throws<FormatException>(() => Cnpj.Parse("11.222.333/0001-00"));
    }

    [Fact]
    public void Equality_IsBasedOnNormalizedValue()
    {
        Assert.Equal(Cnpj.Parse("11.222.333/0001-81"), Cnpj.Parse("11222333000181"));
    }
}
