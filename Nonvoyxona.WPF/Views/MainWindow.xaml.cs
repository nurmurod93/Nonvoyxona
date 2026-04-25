using Nonvoyxona.WPF.ViewModels;
using System.Windows;

namespace Nonvoyxona.WPF.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
