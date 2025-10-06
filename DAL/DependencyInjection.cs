using DAL.Data;
using DAL.Interfaces;
using DAL.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace DAL;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Need connection string!!!", nameof(connectionString));
        }

        services.AddSingleton<IDbConnectionFactory>(serviceProvider => 
            new SqlServerConnectionFactory(connectionString));

        services.AddScoped<ITasksRepository, TasksRepository>();

        return services;
    }
}