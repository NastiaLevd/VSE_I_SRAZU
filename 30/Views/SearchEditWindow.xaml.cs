using System.Windows;
using StudentPerformanceCodeFirst.ViewModels;

namespace StudentPerformanceCodeFirst.Views;

public partial class SearchEditWindow : Window
{
    public SearchEditWindow()
    {
        InitializeComponent();
        DataContext = new SearchEditViewModel();
    }
}
