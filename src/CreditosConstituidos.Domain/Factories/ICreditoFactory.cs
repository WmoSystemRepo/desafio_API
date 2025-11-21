using CreditosConstituidos.Domain.Entities;

namespace CreditosConstituidos.Domain.Factories;

public interface ICreditoFactory
{
    Credito Create(
        string numeroCredito,
        string numeroNfse,
        DateTime dataConstituicao,
        decimal valorIssqn,
        string tipoCredito,
        bool simplesNacional,
        decimal aliquota,
        decimal valorFaturado,
        decimal valorDeducao,
        decimal baseCalculo);
}


