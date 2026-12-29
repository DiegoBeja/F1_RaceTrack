using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using F1App.Services.Interfaces;
using F1App.Services;
using F1App.ViewModels;

namespace F1App;

public partial class App : Application
{
    public IServiceProvider Services { get; private set; }

    public App()
    {
        var services = new ServiceCollection();
        services.AddTransient<HomeViewModel>();
        services.AddTransient<PilotsViewModel>();
        services.AddTransient<ScheduleViewModel>();
        services.AddTransient<TeamsViewModel>();
        services.AddHttpClient<IOpenF1Service, OpenF1Service>(client =>
        {
            client.BaseAddress = new Uri("https://api.openf1.org/v1/");
        });
        Services = services.BuildServiceProvider();
    }
}

