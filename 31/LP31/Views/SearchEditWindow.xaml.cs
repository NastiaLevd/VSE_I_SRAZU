using System.Windows;
using LP31.ViewModels;

namespace LP31.Views;

public partial class SearchEditWindow : Window
{
    public SearchEditWindow()
    {
        InitializeComponent();
        DataContext = new SearchEditViewModel();
    }
}
