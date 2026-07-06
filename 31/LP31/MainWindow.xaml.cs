using System.Windows;
using LP31.ViewModels;
using LP31.Views;

namespace LP31;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _viewModel;
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        _viewModel.LoadAll();
    }

    private void OpenSearchEditWindow_Click(object sender, RoutedEventArgs e)
    {
        var window = new SearchEditWindow
        {
            Owner = this
        };

        window.ShowDialog();
        _viewModel.LoadAll();
    }
}
