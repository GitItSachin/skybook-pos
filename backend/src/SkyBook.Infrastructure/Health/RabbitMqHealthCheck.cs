using Microsoft.Extensions.Diagnostics.HealthChecks;
using RabbitMQ.Client;

namespace SkyBook.Infrastructure.Health;

public sealed class RabbitMqHealthCheck(string connectionString) : IHealthCheck
{
       public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var factory = new ConnectionFactory
            {
                Uri = new Uri(connectionString)
            };
            await using var connection = await factory.CreateConnectionAsync(cancellationToken);
            return HealthCheckResult.Healthy("RabbitMQ is reachable.");
        }
        catch (Exception ex)
        {
            return  HealthCheckResult.Unhealthy("RabbitMQ is not reachable.", ex);
        }
    }
}
