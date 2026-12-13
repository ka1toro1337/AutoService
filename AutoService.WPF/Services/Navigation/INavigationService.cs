
using AutoService.WPF.ViewModels.Base;

namespace AutoService.WPF.Services.Navigation;

public interface INavigationService
{
    ViewModelBase? CurrentViewModel { get; }

    event Action<ViewModelBase>? Navigated;

    void NavigateTo<TViewModel>()
        where TViewModel : ViewModelBase;
}
