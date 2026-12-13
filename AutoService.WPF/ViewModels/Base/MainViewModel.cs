
using AutoService.WPF.Services.Navigation;
using AutoService.WPF.ViewModels.Dashboard;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoService.WPF.ViewModels.Clients;
using AutoService.WPF.ViewModels.Cars;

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
}
