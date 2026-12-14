
using AutoService.WPF.ViewModels.Cars;
using System.Windows.Controls;

namespace AutoService.WPF.Views.Cars;

public partial class CarsView : UserControl
{
    public CarsView()
    {
        InitializeComponent();
    }

    private async void CarsView_Loaded(
        object sender,
        System.Windows.RoutedEventArgs e)
    {
        if (DataContext is CarsViewModel viewModel)
        {
            await viewModel.LoadCarsCommand.ExecuteAsync(null);
        }
    }
}
