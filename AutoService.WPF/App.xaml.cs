
using AutoService.Data.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using AutoService.Core.Services.DependencyInjection;

namespace AutoService.WPF;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;
    private IServiceScope? _appScope;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();

        services.AddData();

        services.AddCoreServices();

        services.AddScoped<MainWindow>();

        _serviceProvider = services.BuildServiceProvider(
            validateScopes: true);

        _appScope = _serviceProvider.CreateScope();

        var mainWindow = _appScope.ServiceProvider
            .GetRequiredService<MainWindow>();

        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _appScope?.Dispose();
        _serviceProvider?.Dispose();

        base.OnExit(e);
    }
}
