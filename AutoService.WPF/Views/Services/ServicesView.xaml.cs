
using AutoService.WPF.ViewModels.Services;
using System.Windows;
using System.Windows.Controls;

namespace AutoService.WPF.Views.Services;

public partial class ServicesView : UserControl
{
    public ServicesView()
    {
        InitializeComponent();
    }

    private async void ServicesView_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        if (DataContext is ServicesViewModel viewModel)
        {
            await viewModel.LoadServicesCommand.ExecuteAsync(null);
        }
    }
}
