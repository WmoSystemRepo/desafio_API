using System.ComponentModel.DataAnnotations;

namespace CreditosConstituidos.Application.DTOs;

public class IntegrarCreditoConstituidoRequest
{
    [Required]
    public List<CreditoDto> Creditos { get; set; } = new();
}

public class CreditoDto
{
    [Required]
    [StringLength(50)]
    public string NumeroCredito { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string NumeroNfse { get; set; } = string.Empty;

    [Required]
    public DateTime DataConstituicao { get; set; }

    [Required]
    [Range(0, double.MaxValue)]
    public decimal ValorIssqn { get; set; }

    [Required]
    [StringLength(50)]
    public string TipoCredito { get; set; } = string.Empty;

    [Required]
    public string SimplesNacional { get; set; } = string.Empty;

    [Required]
    [Range(0, 100)]
    public decimal Aliquota { get; set; }

    [Required]
    [Range(0, double.MaxValue)]
    public decimal ValorFaturado { get; set; }

    [Required]
    [Range(0, double.MaxValue)]
    public decimal ValorDeducao { get; set; }

    [Required]
    [Range(0, double.MaxValue)]
    public decimal BaseCalculo { get; set; }
}


