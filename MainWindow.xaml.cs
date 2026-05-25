using System.Windows;
using SubControl.ViewModels;

namespace SubControl;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
