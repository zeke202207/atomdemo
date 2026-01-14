using AtomUI.Desktop.Controls;
using Avalonia.Controls;

namespace AvaloniaApplication2;

public partial class MainWindow : ReactiveWindow<TestViewModel>
{
    public MainWindow()
    {
        InitializeComponent();
        this.DataContext = new TestViewModel();
    }
}