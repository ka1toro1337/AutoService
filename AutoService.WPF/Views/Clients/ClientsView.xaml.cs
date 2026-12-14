
using AutoService.WPF.ViewModels.Clients;
using System.Windows;
using System.Windows.Controls;

namespace AutoService.WPF.Views.Clients;

public partial class ClientsView : UserControl
{
    public ClientsView()
    {
        InitializeComponent();
    }

    private async void ClientsView_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        if (DataContext is ClientsViewModel viewModel)
        {
            await viewModel.LoadClientsCommand.ExecuteAsync(null);
        }
    }
}
