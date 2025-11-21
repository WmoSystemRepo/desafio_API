namespace CreditosConstituidos.Domain.ValueObjects;

public static class SimplesNacional
{
    public const string Sim = "Sim";
    public const string Nao = "Não";

    public static bool ToBoolean(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException("Valor não pode ser nulo ou vazio.", nameof(valor));

        return valor.Trim().Equals(Sim, StringComparison.OrdinalIgnoreCase);
    }

    public static string FromBoolean(bool valor)
    {
        return valor ? Sim : Nao;
    }

    public static bool IsValid(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return false;

        var valorNormalizado = valor.Trim();
        return valorNormalizado.Equals(Sim, StringComparison.OrdinalIgnoreCase) ||
               valorNormalizado.Equals(Nao, StringComparison.OrdinalIgnoreCase);
    }
}


