using Avalonia;
using Avalonia.Controls;
using HostelManagement.Presentation.ViewModels;

namespace HostelManagement.Mac.Views;

/// <summary>Main window with the left-hand menu. Code-behind only handles sign-out.</summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private MainViewModel ViewModel => (MainViewModel)DataContext!;

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        ViewModel.SignedOut += OnSignedOut;
    }

    private void OnSignedOut(object? sender, EventArgs e)
    {
        ViewModel.SignedOut -= OnSignedOut;
        ((App)Application.Current!).Navigator.ShowSignIn(closing: this);
    }
}
