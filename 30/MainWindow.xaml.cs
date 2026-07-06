using System.Windows;
using StudentPerformanceCodeFirst.ViewModels;

namespace StudentPerformanceCodeFirst;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _viewModel;
        Loaded += (_, _) => _viewModel.LoadData();
    }
}
