
using AutoService.WPF.ViewModels.Base;
using System.Windows;

namespace AutoService.WPF;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
    }
}
