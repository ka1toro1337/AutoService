
using AutoService.WPF.ViewModels.Services;
using System.Windows;

namespace AutoService.WPF.Views.Services;

public partial class ServiceEditWindow : Window
{
    public ServiceEditWindow(ServiceEditViewModel viewModel)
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
