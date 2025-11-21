using CreditosConstituidos.Application.DTOs;
using CreditosConstituidos.Application.Interfaces;
using CreditosConstituidos.Application.Mappers;
using CreditosConstituidos.Domain.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CreditosConstituidos.Application.Services;

public class CreditoService : ICreditoService
{
    private readonly IKafkaProducer _kafkaProducer;
    private readonly ICreditoRepository _creditoRepository;
    private readonly IConfiguration _configuration;
    private readonly ILogger<CreditoService> _logger;

    public CreditoService(
        IKafkaProducer kafkaProducer,
        ICreditoRepository creditoRepository,
        IConfiguration configuration,
        ILogger<CreditoService> logger)
    {
        _kafkaProducer = kafkaProducer;
        _creditoRepository = creditoRepository;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task IntegrarCreditosConstituidosAsync(List<DTOs.CreditoDto> creditos, CancellationToken cancellationToken = default)
    {
        var topicName = _configuration["Kafka:TopicName"] ?? "integrar-credito-constituido-entry";

        foreach (var creditoDto in creditos)
        {
            try
            {
                await _kafkaProducer.PublishAsync(topicName, creditoDto, cancellationToken);
                _logger.LogInformation("Mensagem publicada para crédito {NumeroCredito}", creditoDto.NumeroCredito);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao publicar mensagem para crédito {NumeroCredito}", creditoDto.NumeroCredito);
                throw;
            }
        }
    }

    public async Task<CreditoResponse?> ObterPorNumeroCreditoAsync(string numeroCredito, CancellationToken cancellationToken = default)
    {
        var credito = await _creditoRepository.ObterPorNumeroCreditoAsync(numeroCredito, cancellationToken);
        return credito != null ? CreditoMapper.ToResponse(credito) : null;
    }

    public async Task<IEnumerable<CreditoResponse>> ObterPorNumeroNfseAsync(string numeroNfse, CancellationToken cancellationToken = default)
    {
        var creditos = await _creditoRepository.ObterPorNumeroNfseAsync(numeroNfse, cancellationToken);
        return CreditoMapper.ToResponseList(creditos);
    }
}

