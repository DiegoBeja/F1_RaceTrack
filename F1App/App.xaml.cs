using System;
using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using F1App.Services.Interfaces;
using F1App.Services;

namespace F1App;

public partial class App : Application
{
    public IServiceProvider Services { get; private set; }

    public App()
    {
        var services = new ServiceCollection();
        services.AddHttpClient<IOpenF1Service, OpenF1Service>(client =>
        {
            client.BaseAddress = new Uri("https://api.openf1.org/v1/");
        });
        Services = services.BuildServiceProvider();
    }
}

