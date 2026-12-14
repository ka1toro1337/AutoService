
using AutoService.WPF.ViewModels.Clients;
using System.Windows;

namespace AutoService.WPF.Views.Clients;

public partial class ClientEditWindow : Window
{
    public ClientEditWindow(ClientEditViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;

        viewModel.CloseRequested += OnCloseRequested;
    }

    private void OnCloseRequested(bool result)
    {
        DialogResult = result;
        Close();
    }
}
