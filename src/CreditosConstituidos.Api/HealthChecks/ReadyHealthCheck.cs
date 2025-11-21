using CreditosConstituidos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace CreditosConstituidos.Api.HealthChecks;

public class ReadyHealthCheck : IHealthCheck
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IConfiguration _configuration;

    public ReadyHealthCheck(ApplicationDbContext dbContext, IConfiguration configuration)
    {
        _dbContext = dbContext;
        _configuration = configuration;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var healthData = new Dictionary<string, object>();

        try
        {
            var canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken);
            healthData["database"] = canConnect ? "connected" : "disconnected";

            if (!canConnect)
            {
                return HealthCheckResult.Unhealthy("Database connection failed", data: healthData);
            }

            var kafkaBootstrapServers = _configuration["Kafka:BootstrapServers"];
            healthData["kafka"] = string.IsNullOrEmpty(kafkaBootstrapServers) ? "not configured" : "configured";

            return HealthCheckResult.Healthy("Service is ready", healthData);
        }
        catch (Exception ex)
        {
            healthData["error"] = ex.Message;
            return HealthCheckResult.Unhealthy("Health check failed", ex, healthData);
        }
    }
}
