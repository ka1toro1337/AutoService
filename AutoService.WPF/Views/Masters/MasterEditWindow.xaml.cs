
using AutoService.WPF.ViewModels.Masters;
using System.Windows;

namespace AutoService.WPF.Views.Masters;

public partial class MasterEditWindow : Window
{
    public MasterEditWindow(MasterEditViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;

        viewModel.CloseRequested += result =>
        {
            DialogResult = result;
            Close();
        };
    }
}
