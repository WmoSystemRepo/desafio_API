using CreditosConstituidos.Application.DTOs;
using CreditosConstituidos.Application.Interfaces;
using CreditosConstituidos.Application.Services;
using CreditosConstituidos.Domain.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CreditosConstituidos.Tests.Services;

public class CreditoServiceTests
{
    private readonly Mock<IKafkaProducer> _kafkaProducerMock;
    private readonly Mock<ICreditoRepository> _repositoryMock;
    private readonly Mock<IConfiguration> _configurationMock;
    private readonly Mock<ILogger<CreditoService>> _loggerMock;
    private readonly CreditoService _service;

    public CreditoServiceTests()
    {
        _kafkaProducerMock = new Mock<IKafkaProducer>();
        _repositoryMock = new Mock<ICreditoRepository>();
        _configurationMock = new Mock<IConfiguration>();
        _loggerMock = new Mock<ILogger<CreditoService>>();

        _configurationMock.Setup(c => c["Kafka:TopicName"]).Returns("integrar-credito-constituido-entry");

        _service = new CreditoService(
            _kafkaProducerMock.Object,
            _repositoryMock.Object,
            _configurationMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task IntegrarCreditosConstituidosAsync_ComListaValida_DevePublicarMensagens()
    {
        var creditos = new List<CreditoDto>
        {
            new CreditoDto
            {
                NumeroCredito = "123456",
                NumeroNfse = "7891011",
                DataConstituicao = DateTime.Now,
                ValorIssqn = 1500.75m,
                TipoCredito = "ISSQN",
                SimplesNacional = "Sim",
                Aliquota = 5.0m,
                ValorFaturado = 30000.00m,
                ValorDeducao = 5000.00m,
                BaseCalculo = 25000.00m
            }
        };

        await _service.IntegrarCreditosConstituidosAsync(creditos);

        _kafkaProducerMock.Verify(
            x => x.PublishAsync(
                It.Is<string>(s => s == "integrar-credito-constituido-entry"),
                It.IsAny<CreditoDto>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}

