
using AutoService.WPF.ViewModels.Cars;
using System.Windows;

namespace AutoService.WPF.Views.Cars;

public partial class CarEditWindow : Window
{
    public CarEditWindow(CarEditViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;

        viewModel.CloseRequested += result =>
        {
            DialogResult = result;
            Close();
        };

        Loaded += async (_, _) =>
        {
            await viewModel.InitializeAsync();
        };
    }
}
