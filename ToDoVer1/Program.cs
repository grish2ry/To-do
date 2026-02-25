global using ConsoleApp1;
global using ConsoleApp1.Repositories;
global using ConsoleApp1.Services;
global using ConsoleApp1.UI;
global using ConsoleApp1.Loggers;
global using ConsoleApp1.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;


internal class Program
{
    private static void Main(string[] args)
    {
        ServiceCollection services = new ServiceCollection();
        

        services.AddTransient<IUserInterface, ConsoleUserInterface>();
        services.AddSingleton<ILogger, FileLogger>();
        services.AddTransient<ITaskRepository, FileTaskRepository>();
        services.AddTransient<ITaskService, TaskService>();
        services.AddTransient<App>();

        var serviceProvider = services.BuildServiceProvider();
        var app = serviceProvider.GetService<App>();

        app.Run();
    }

}
