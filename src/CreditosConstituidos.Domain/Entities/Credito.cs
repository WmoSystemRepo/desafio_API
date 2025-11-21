namespace CreditosConstituidos.Domain.Entities;

public class Credito
{
    public long Id { get; set; }
    public string NumeroCredito { get; set; } = string.Empty;
    public string NumeroNfse { get; set; } = string.Empty;
    public DateTime DataConstituicao { get; set; }
    public decimal ValorIssqn { get; set; }
    public string TipoCredito { get; set; } = string.Empty;
    public bool SimplesNacional { get; set; }
    public decimal Aliquota { get; set; }
    public decimal ValorFaturado { get; set; }
    public decimal ValorDeducao { get; set; }
    public decimal BaseCalculo { get; set; }

    public void Validar()
    {
        if (string.IsNullOrWhiteSpace(NumeroCredito))
            throw new ArgumentException("Número do crédito é obrigatório.", nameof(NumeroCredito));

        if (string.IsNullOrWhiteSpace(NumeroNfse))
            throw new ArgumentException("Número da NFS-e é obrigatório.", nameof(NumeroNfse));

        if (string.IsNullOrWhiteSpace(TipoCredito))
            throw new ArgumentException("Tipo de crédito é obrigatório.", nameof(TipoCredito));

        if (DataConstituicao == default)
            throw new ArgumentException("Data de constituição é obrigatória.", nameof(DataConstituicao));

        if (ValorIssqn < 0)
            throw new ArgumentException("Valor do ISSQN não pode ser negativo.", nameof(ValorIssqn));

        if (Aliquota < 0 || Aliquota > 100)
            throw new ArgumentException("Alíquota deve estar entre 0 e 100.", nameof(Aliquota));

        if (ValorFaturado < 0)
            throw new ArgumentException("Valor faturado não pode ser negativo.", nameof(ValorFaturado));

        if (ValorDeducao < 0)
            throw new ArgumentException("Valor de dedução não pode ser negativo.", nameof(ValorDeducao));

        if (BaseCalculo < 0)
            throw new ArgumentException("Base de cálculo não pode ser negativa.", nameof(BaseCalculo));
    }
}
