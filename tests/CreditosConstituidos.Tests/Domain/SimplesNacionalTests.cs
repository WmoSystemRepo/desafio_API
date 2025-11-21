using CreditosConstituidos.Domain.ValueObjects;
using Xunit;

namespace CreditosConstituidos.Tests.Domain;

public class SimplesNacionalTests
{
    [Theory]
    [InlineData("Sim", true)]
    [InlineData("SIM", true)]
    [InlineData("sim", true)]
    [InlineData("Não", false)]
    [InlineData("NÃO", false)]
    [InlineData("nao", false)]
    public void ToBoolean_ComValoresValidos_DeveRetornarBooleanCorreto(string valor, bool esperado)
    {
        var resultado = SimplesNacional.ToBoolean(valor);
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public void ToBoolean_ComValorInvalido_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() => SimplesNacional.ToBoolean(""));
        Assert.Throws<ArgumentException>(() => SimplesNacional.ToBoolean(null!));
    }

    [Fact]
    public void FromBoolean_ComTrue_DeveRetornarSim()
    {
        var resultado = SimplesNacional.FromBoolean(true);
        Assert.Equal("Sim", resultado);
    }

    [Fact]
    public void FromBoolean_ComFalse_DeveRetornarNao()
    {
        var resultado = SimplesNacional.FromBoolean(false);
        Assert.Equal("Não", resultado);
    }

    [Theory]
    [InlineData("Sim", true)]
    [InlineData("Não", true)]
    [InlineData("SIM", true)]
    [InlineData("Invalid", false)]
    [InlineData("", false)]
    public void IsValid_ComValoresDiversos_DeveRetornarCorreto(string valor, bool esperado)
    {
        var resultado = SimplesNacional.IsValid(valor);
        Assert.Equal(esperado, resultado);
    }
}


