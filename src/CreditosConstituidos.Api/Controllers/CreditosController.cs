using CreditosConstituidos.Application.DTOs;
using CreditosConstituidos.Application.Interfaces;
using CreditosConstituidos.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CreditosConstituidos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CreditosController : ControllerBase
{
    private readonly ICreditoService _creditoService;
    private readonly IKafkaProducer _kafkaProducer;
    private readonly IConfiguration _configuration;
    private readonly ILogger<CreditosController> _logger;

    public CreditosController(
        ICreditoService creditoService,
        IKafkaProducer kafkaProducer,
        IConfiguration configuration,
        ILogger<CreditosController> logger)
    {
        _creditoService = creditoService;
        _kafkaProducer = kafkaProducer;
        _configuration = configuration;
        _logger = logger;
    }

    [HttpPost("integrar-credito-constituido")]
    [ProducesResponseType(typeof(IntegrarCreditoConstituidoResponse), StatusCodes.Status202Accepted)]
    public async Task<IActionResult> IntegrarCreditoConstituido(
        [FromBody] List<CreditoDto> creditos,
        CancellationToken cancellationToken = default)
    {
        await _creditoService.IntegrarCreditosConstituidosAsync(creditos, cancellationToken);
        return Accepted(new IntegrarCreditoConstituidoResponse { Success = true });
    }

    [HttpGet("{numeroNfse}")]
    [ProducesResponseType(typeof(List<CreditoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterPorNumeroNfse(
        string numeroNfse,
        CancellationToken cancellationToken = default)
    {
        var creditos = await _creditoService.ObterPorNumeroNfseAsync(numeroNfse, cancellationToken);
        
        await PublicarEventoAuditoriaAsync("ConsultaPorNfse", numeroNfse, cancellationToken);
        
        return Ok(creditos);
    }

    [HttpGet("credito/{numeroCredito}")]
    [ProducesResponseType(typeof(CreditoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorNumeroCredito(
        string numeroCredito,
        CancellationToken cancellationToken = default)
    {
        var credito = await _creditoService.ObterPorNumeroCreditoAsync(numeroCredito, cancellationToken);
        
        if (credito == null)
            return NotFound();

        await PublicarEventoAuditoriaAsync("ConsultaPorNumeroCredito", numeroCredito, cancellationToken);
        
        return Ok(credito);
    }

    private async Task PublicarEventoAuditoriaAsync(string tipoConsulta, string identificador, CancellationToken cancellationToken)
    {
        try
        {
            var evento = new ConsultaAuditoriaEvent
            {
                TipoConsulta = tipoConsulta,
                Identificador = identificador,
                DataHora = DateTime.UtcNow
            };

            var topicName = _configuration["Kafka:AuditoriaTopicName"] ?? "consulta-auditoria";
            await _kafkaProducer.PublishAsync(topicName, evento, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Erro ao publicar evento de auditoria para consulta {TipoConsulta}", tipoConsulta);
        }
    }
}

public class IntegrarCreditoConstituidoResponse
{
    public bool Success { get; set; }
}

