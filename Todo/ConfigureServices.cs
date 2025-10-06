using DAL;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Todo.Interfaces;
using Todo.Services;

namespace Todo;

public static class ConfigureServices
{
    public static IServiceCollection Services()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();
        
        var connectionString = configuration.GetConnectionString("SqlServer")!;

        var services = new ServiceCollection();
        services.AddDataAccessLayer(connectionString);
        services.AddScoped<ITasksServices, TasksServices>();

        return services;
    }
}