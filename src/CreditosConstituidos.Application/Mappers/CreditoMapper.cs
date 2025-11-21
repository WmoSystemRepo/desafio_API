using CreditosConstituidos.Application.DTOs;
using CreditosConstituidos.Domain.Entities;
using CreditosConstituidos.Domain.Factories;
using CreditosConstituidos.Domain.ValueObjects;

namespace CreditosConstituidos.Application.Mappers;

public static class CreditoMapper
{
    public static Credito ToDomain(CreditoDto dto, ICreditoFactory? factory = null)
    {
        var simplesNacionalBool = SimplesNacional.ToBoolean(dto.SimplesNacional);

        if (factory != null)
        {
            return factory.Create(
                dto.NumeroCredito,
                dto.NumeroNfse,
                dto.DataConstituicao,
                dto.ValorIssqn,
                dto.TipoCredito,
                simplesNacionalBool,
                dto.Aliquota,
                dto.ValorFaturado,
                dto.ValorDeducao,
                dto.BaseCalculo);
        }

        var credito = new Credito
        {
            NumeroCredito = dto.NumeroCredito,
            NumeroNfse = dto.NumeroNfse,
            DataConstituicao = dto.DataConstituicao,
            ValorIssqn = dto.ValorIssqn,
            TipoCredito = dto.TipoCredito,
            SimplesNacional = simplesNacionalBool,
            Aliquota = dto.Aliquota,
            ValorFaturado = dto.ValorFaturado,
            ValorDeducao = dto.ValorDeducao,
            BaseCalculo = dto.BaseCalculo
        };
        
        credito.Validar();
        return credito;
    }

    public static CreditoResponse ToResponse(Credito credito)
    {
        return new CreditoResponse
        {
            NumeroCredito = credito.NumeroCredito,
            NumeroNfse = credito.NumeroNfse,
            DataConstituicao = credito.DataConstituicao,
            ValorIssqn = credito.ValorIssqn,
            TipoCredito = credito.TipoCredito,
            SimplesNacional = SimplesNacional.FromBoolean(credito.SimplesNacional),
            Aliquota = credito.Aliquota,
            ValorFaturado = credito.ValorFaturado,
            ValorDeducao = credito.ValorDeducao,
            BaseCalculo = credito.BaseCalculo
        };
    }

    public static List<CreditoResponse> ToResponseList(IEnumerable<Credito> creditos)
    {
        return creditos.Select(ToResponse).ToList();
    }
}
