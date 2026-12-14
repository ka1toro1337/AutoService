
using AutoService.WPF.Services.Navigation;
using AutoService.WPF.ViewModels.Cars;
using AutoService.WPF.ViewModels.Clients;
using AutoService.WPF.ViewModels.Dashboard;
using AutoService.WPF.ViewModels.Masters;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoService.WPF.ViewModels.Services;
using AutoService.WPF.ViewModels.RepairOrders;
using AutoService.WPF.ViewModels.Reports;

namespace AutoService.WPF.ViewModels.Base;

public partial class MainViewModel : ViewModelBase
{
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private string _windowTitle = "АвтоСервис";

    [ObservableProperty]
    private ViewModelBase? _currentViewModel;

    public MainViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;

        _navigationService.Navigated += OnNavigated;

        _navigationService.NavigateTo<DashboardViewModel>();
    }

    private void OnNavigated(ViewModelBase viewModel)
    {
        CurrentViewModel = viewModel;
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
