
using AutoService.WPF.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using AutoService.WPF.ViewModels.Dashboard;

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
}
