
using AutoService.WPF.ViewModels.Masters;
using System.Windows;
using System.Windows.Controls;

namespace AutoService.WPF.Views.Masters;

public partial class MastersView : UserControl
{
    public MastersView()
    {
        InitializeComponent();
    }

    private async void MastersView_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        if (DataContext is MastersViewModel viewModel)
        {
            await viewModel.LoadMastersCommand.ExecuteAsync(null);
        }
    }
}
