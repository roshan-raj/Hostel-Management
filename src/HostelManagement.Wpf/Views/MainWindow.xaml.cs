using System.Windows;
using HostelManagement.Presentation.ViewModels;

namespace HostelManagement.Wpf.Views;

/// <summary>Main window with the left-hand menu. Code-behind only handles sign-out.</summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private MainViewModel ViewModel => (MainViewModel)DataContext;

    // The first page loads its data as soon as the view model picks it.
    private void OnLoaded(object sender, RoutedEventArgs e) => ViewModel.SignedOut += OnSignedOut;

    private void OnSignedOut(object? sender, EventArgs e)
    {
        ViewModel.SignedOut -= OnSignedOut;
        ((App)Application.Current).Navigator.ShowSignIn(closing: this);
    }
}
