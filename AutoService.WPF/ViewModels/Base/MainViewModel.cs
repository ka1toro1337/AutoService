
using CommunityToolkit.Mvvm.ComponentModel;

namespace AutoService.WPF.ViewModels.Base;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _windowTitle = "АвтоСервис";

    [ObservableProperty]
    private ViewModelBase? _currentViewModel;
}
