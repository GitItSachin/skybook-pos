using Microsoft.Extensions.DependencyInjection;
using SkyBook.Infrastructure.Health;
using Microsoft.Extensions.Configuration;

namespace SkyBook.Infrastructure;

public static class DependencyInjection
{
public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var sql = configuration.GetConnectionString("SQLServer")
            ?? throw new InvalidOperationException("SQLServer connection string is not configured.");
        var rabbitMqConnectionString = configuration.GetConnectionString("RabbitMQ")
            ?? throw new InvalidOperationException("RabbitMQ connection string is not configured.");

        services.AddHealthChecks()
            .AddSqlServer(sql, name: "SQLServer", tags: new[] { "ready" })
            .AddCheck("RabbitMQ", new RabbitMqHealthCheck(rabbitMqConnectionString), tags: [ "ready" ]);

        return services;
    }
}
