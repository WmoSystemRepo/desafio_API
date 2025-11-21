using CreditosConstituidos.Application.Interfaces;
using CreditosConstituidos.Domain.Factories;
using CreditosConstituidos.Domain.Repositories;
using CreditosConstituidos.Infrastructure.Data;
using CreditosConstituidos.Infrastructure.Messaging;
using CreditosConstituidos.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CreditosConstituidos.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PostgreSQL")
            ?? throw new InvalidOperationException("Connection string 'PostgreSQL' not found.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<ICreditoRepository, CreditoRepository>();
        services.AddScoped<ICreditoFactory, Domain.Factories.CreditoFactory>();

        var kafkaBootstrapServers = configuration["Kafka:BootstrapServers"]
            ?? throw new InvalidOperationException("Kafka:BootstrapServers not configured.");

        services.AddSingleton<IKafkaProducer>(sp =>
        {
            var logger = sp.GetRequiredService<ILogger<KafkaProducer>>();
            return new KafkaProducer(kafkaBootstrapServers, logger);
        });

        services.AddScoped<IKafkaConsumer>(sp =>
        {
            var logger = sp.GetRequiredService<ILogger<KafkaConsumer>>();
            var groupId = configuration["Kafka:GroupId"] ?? "creditos-constituidos-worker";
            return new KafkaConsumer(kafkaBootstrapServers, groupId, logger);
        });

        return services;
    }
}

