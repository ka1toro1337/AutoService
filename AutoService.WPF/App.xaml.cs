
using AutoService.Core.Services.DependencyInjection;
using AutoService.Data.DependencyInjection;
using AutoService.WPF.Services.Dialogs;
using AutoService.WPF.Services.Navigation;
using AutoService.WPF.Services.Notifications;
using AutoService.WPF.ViewModels.Base;
using AutoService.WPF.ViewModels.Cars;
using AutoService.WPF.ViewModels.Clients;
using AutoService.WPF.ViewModels.Dashboard;
using AutoService.WPF.ViewModels.Masters;
using AutoService.WPF.ViewModels.RepairOrders;
using AutoService.WPF.ViewModels.Services;
using AutoService.WPF.ViewModels.Reports;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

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

        services.AddScoped<INavigationService, NavigationService>();

        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<INotificationService, NotificationService>();

        services.AddScoped<MainViewModel>();

        services.AddTransient<ClientsViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<CarsViewModel>();
        services.AddTransient<MastersViewModel>();
        services.AddTransient<ServicesViewModel>();
        services.AddTransient<RepairOrdersViewModel>();
        services.AddTransient<ReportViewModel>();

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
