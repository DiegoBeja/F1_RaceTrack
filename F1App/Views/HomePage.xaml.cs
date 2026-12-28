using System.Windows;
using System.Windows.Controls;
using F1App.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace F1App.Views;

public partial class HomePage : Page
{
    private readonly HomeViewModel _viewModel;
    public HomePage()
    {
        InitializeComponent();
        _viewModel = ((App)Application.Current).Services.GetRequiredService<HomeViewModel>();
        DataContext = _viewModel;
        Loaded += HomePage_Loaded;
    }

    private async void HomePage_Loaded(object sender, RoutedEventArgs e)
    {
        await _viewModel.LoadAsync();
    }

}