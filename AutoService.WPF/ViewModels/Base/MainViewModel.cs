
using AutoService.WPF.Services.Navigation;
using AutoService.WPF.Services.Notifications;
using AutoService.WPF.ViewModels.Cars;
using AutoService.WPF.ViewModels.Clients;
using AutoService.WPF.ViewModels.Dashboard;
using AutoService.WPF.ViewModels.Masters;
using AutoService.WPF.ViewModels.Services;
using AutoService.WPF.ViewModels.RepairOrders;
using AutoService.WPF.ViewModels.Reports;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace AutoService.WPF.ViewModels.Base;

public partial class MainViewModel : ViewModelBase
{
    private readonly INavigationService _navigationService;
    private readonly INotificationService _notificationService;

    [ObservableProperty]
    private string _windowTitle = "АвтоСервис";

    [ObservableProperty]
    private ViewModelBase? _currentViewModel;

    [ObservableProperty]
    private string _activeNavigationKey = "Dashboard";

    public ObservableCollection<NotificationItem> Notifications =>
        _notificationService.Notifications;

    public MainViewModel(
        INavigationService navigationService,
        INotificationService notificationService)
    {
        _navigationService = navigationService;
        _notificationService = notificationService;

        _navigationService.Navigated += OnNavigated;

        _navigationService.NavigateTo<DashboardViewModel>();
    }

    private void OnNavigated(ViewModelBase viewModel)
    {
        CurrentViewModel = viewModel;

        ActiveNavigationKey = viewModel switch
        {
            DashboardViewModel => "Dashboard",
            ClientsViewModel => "Clients",
            CarsViewModel => "Cars",
            MastersViewModel => "Masters",
            ServicesViewModel => "Services",
            RepairOrdersViewModel => "RepairOrders",
            ReportViewModel => "Reports",
            _ => string.Empty
        };
    }

    [RelayCommand]
    private void ShowDashboard()
    {
        _navigationService.NavigateTo<DashboardViewModel>();
    }

    [RelayCommand]
    private void ShowClients()
    {
        _navigationService.NavigateTo<ClientsViewModel>();
    }

    [RelayCommand]
    private void ShowCars()
    {
        _navigationService.NavigateTo<CarsViewModel>();
    }

    [RelayCommand]
    private void ShowMasters()
    {
        _navigationService.NavigateTo<MastersViewModel>();
    }

    [RelayCommand]
    private void ShowServices()
    {
        _navigationService.NavigateTo<ServicesViewModel>();
    }

    [RelayCommand]
    private void ShowRepairOrders()
    {
        _navigationService.NavigateTo<RepairOrdersViewModel>();
    }

    [RelayCommand]
    private void ShowReports()
    {
        _navigationService.NavigateTo<ReportViewModel>();
    }
}
