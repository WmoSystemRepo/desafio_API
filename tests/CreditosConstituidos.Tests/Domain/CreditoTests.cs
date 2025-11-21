using CreditosConstituidos.Domain.Entities;
using Xunit;

namespace CreditosConstituidos.Tests.Domain;

public class CreditoTests
{
    [Fact]
    public void Validar_ComDadosValidos_NaoDeveLancarExcecao()
    {
        var credito = new Credito
        {
            NumeroCredito = "123456",
            NumeroNfse = "7891011",
            DataConstituicao = DateTime.Now,
            ValorIssqn = 1500.75m,
            TipoCredito = "ISSQN",
            SimplesNacional = true,
            Aliquota = 5.0m,
            ValorFaturado = 30000.00m,
            ValorDeducao = 5000.00m,
            BaseCalculo = 25000.00m
        };

        var exception = Record.Exception(() => credito.Validar());
        Assert.Null(exception);
    }

    [Fact]
    public void Validar_ComNumeroCreditoVazio_DeveLancarExcecao()
    {
        var credito = new Credito
        {
            NumeroCredito = "",
            NumeroNfse = "7891011",
            DataConstituicao = DateTime.Now,
            ValorIssqn = 1500.75m,
            TipoCredito = "ISSQN",
            SimplesNacional = true,
            Aliquota = 5.0m,
            ValorFaturado = 30000.00m,
            ValorDeducao = 5000.00m,
            BaseCalculo = 25000.00m
        };

        Assert.Throws<ArgumentException>(() => credito.Validar());
    }

    [Fact]
    public void Validar_ComAliquotaInvalida_DeveLancarExcecao()
    {
        var credito = new Credito
        {
            NumeroCredito = "123456",
            NumeroNfse = "7891011",
            DataConstituicao = DateTime.Now,
            ValorIssqn = 1500.75m,
            TipoCredito = "ISSQN",
            SimplesNacional = true,
            Aliquota = 150.0m,
            ValorFaturado = 30000.00m,
            ValorDeducao = 5000.00m,
            BaseCalculo = 25000.00m
        };

        Assert.Throws<ArgumentException>(() => credito.Validar());
    }
}


