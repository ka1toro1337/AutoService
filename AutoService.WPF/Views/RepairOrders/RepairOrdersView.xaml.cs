
using AutoService.WPF.ViewModels.RepairOrders;
using System.Windows;
using System.Windows.Controls;

namespace AutoService.WPF.Views.RepairOrders;

public partial class RepairOrdersView : UserControl
{
    public RepairOrdersView()
    {
        InitializeComponent();
    }

    private async void RepairOrdersView_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        if (DataContext is RepairOrdersViewModel viewModel)
        {
            await viewModel.LoadOrdersCommand.ExecuteAsync(null);
        }
    }
}
