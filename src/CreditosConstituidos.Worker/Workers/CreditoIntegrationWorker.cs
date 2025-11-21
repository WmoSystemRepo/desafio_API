using CreditosConstituidos.Application.Interfaces;
using CreditosConstituidos.Application.Mappers;
using CreditosConstituidos.Domain.Entities;
using CreditosConstituidos.Domain.Factories;
using CreditosConstituidos.Domain.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text.Json;

namespace CreditosConstituidos.Worker.Workers;

public class CreditoIntegrationWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;
    private readonly ILogger<CreditoIntegrationWorker> _logger;

    public CreditoIntegrationWorker(
        IServiceProvider serviceProvider,
        IConfiguration configuration,
        ILogger<CreditoIntegrationWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var topicName = _configuration["Kafka:TopicName"] ?? "integrar-credito-constituido-entry";

        _logger.LogInformation("Worker iniciado. Consumindo mensagens do tópico {TopicName}", topicName);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var kafkaConsumer = scope.ServiceProvider.GetRequiredService<IKafkaConsumer>();
                    var messages = await kafkaConsumer.ConsumeAsync(topicName, maxMessages: 10, stoppingToken);

                    foreach (var message in messages)
                    {
                        try
                        {
                            await ProcessarMensagemAsync(message, scope, stoppingToken);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Erro ao processar mensagem: {Message}", message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao consumir mensagens do Kafka");
            }

            await Task.Delay(TimeSpan.FromMilliseconds(500), stoppingToken);
        }
    }

    private async Task ProcessarMensagemAsync(string message, IServiceScope scope, CancellationToken cancellationToken)
    {
        try
        {
            var creditoDto = JsonSerializer.Deserialize<CreditosConstituidos.Application.DTOs.CreditoDto>(message);
            
            if (creditoDto == null)
            {
                _logger.LogWarning("Mensagem inválida: {Message}", message);
                return;
            }

            var creditoFactory = scope.ServiceProvider.GetRequiredService<ICreditoFactory>();
            var creditoRepository = scope.ServiceProvider.GetRequiredService<ICreditoRepository>();

            var credito = CreditoMapper.ToDomain(creditoDto, creditoFactory);

            var existe = await creditoRepository.ExistePorNumeroCreditoAsync(credito.NumeroCredito, cancellationToken);
            if (existe)
            {
                _logger.LogWarning("Crédito {NumeroCredito} já existe. Ignorando.", credito.NumeroCredito);
                return;
            }

            await creditoRepository.AdicionarAsync(credito, cancellationToken);
            _logger.LogInformation("Crédito {NumeroCredito} persistido com sucesso", credito.NumeroCredito);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Erro ao desserializar mensagem: {Message}", message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar crédito da mensagem: {Message}", message);
            throw;
        }
    }
}

