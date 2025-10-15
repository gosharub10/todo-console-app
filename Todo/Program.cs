using Microsoft.Extensions.DependencyInjection;
using Todo.Interfaces;

namespace Todo;

public static class Program
{
    public static void Main(string[] args)
    { 
        var services = ConfigureServices.Services();
        var provider = services.BuildServiceProvider();
        
        using var scope = provider.CreateScope();
        var tasksServices = scope.ServiceProvider.GetRequiredService<ITasksServices>();
        
        Run.Start(tasksServices);
    }
}