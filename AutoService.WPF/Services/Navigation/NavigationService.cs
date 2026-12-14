
using AutoService.WPF.ViewModels.Base;
using Microsoft.Extensions.DependencyInjection;

namespace AutoService.WPF.Services.Navigation;

public class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;

    public ViewModelBase? CurrentViewModel { get; private set; }

    public event Action<ViewModelBase>? Navigated;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void NavigateTo<TViewModel>()
        where TViewModel : ViewModelBase
    {
        var viewModel = _serviceProvider
            .GetRequiredService<TViewModel>();

        CurrentViewModel = viewModel;

        Navigated?.Invoke(viewModel);
    }
}
