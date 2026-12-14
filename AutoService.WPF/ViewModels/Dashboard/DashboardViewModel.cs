
using AutoService.WPF.ViewModels.Base;

namespace AutoService.WPF.ViewModels.Dashboard;

public partial class DashboardViewModel : ViewModelBase
{
    public string WelcomeMessage => "Добро пожаловать в АвтоСервис!";

    public string Description =>
        "Система учёта и управления заявками на ремонт автомобилей.";
}
