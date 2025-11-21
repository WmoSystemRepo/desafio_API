namespace CreditosConstituidos.Application.DTOs;

public class ConsultaAuditoriaEvent
{
    public string TipoConsulta { get; set; } = string.Empty;
    public string Identificador { get; set; } = string.Empty;
    public DateTime DataHora { get; set; } = DateTime.UtcNow;
}


