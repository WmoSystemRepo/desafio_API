using CreditosConstituidos.Domain.Entities;

namespace CreditosConstituidos.Domain.Factories;

public class CreditoFactory : ICreditoFactory
{
    public Credito Create(
        string numeroCredito,
        string numeroNfse,
        DateTime dataConstituicao,
        decimal valorIssqn,
        string tipoCredito,
        bool simplesNacional,
        decimal aliquota,
        decimal valorFaturado,
        decimal valorDeducao,
        decimal baseCalculo)
    {
        var credito = new Credito
        {
            NumeroCredito = numeroCredito,
            NumeroNfse = numeroNfse,
            DataConstituicao = dataConstituicao,
            ValorIssqn = valorIssqn,
            TipoCredito = tipoCredito,
            SimplesNacional = simplesNacional,
            Aliquota = aliquota,
            ValorFaturado = valorFaturado,
            ValorDeducao = valorDeducao,
            BaseCalculo = baseCalculo
        };

        credito.Validar();
        return credito;
    }
}
