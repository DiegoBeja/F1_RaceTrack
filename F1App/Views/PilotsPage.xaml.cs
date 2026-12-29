using System.Windows;
using System.Windows.Controls;
using F1App.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace F1App.Views;

public partial class PilotsPage : Page
{
    private readonly PilotsViewModel _viewModel;
    public PilotsPage()
    {
        InitializeComponent();
        _viewModel = ((App)Application.Current).Services.GetRequiredService<PilotsViewModel>();
        DataContext = _viewModel;
        Loaded += PilotsPage_Loaded;
    }

    private async void PilotsPage_Loaded(object sender, RoutedEventArgs e)
    {
        await _viewModel.LoadAsync(9158);
    }
}