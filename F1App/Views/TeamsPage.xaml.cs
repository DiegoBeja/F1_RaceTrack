using System.Windows;
using System.Windows.Controls;
using F1App.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace F1App.Views;

public partial class TeamsPage : Page
{
    private readonly TeamsViewModel _viewModel;
    public TeamsPage()
    {
        Application.LoadComponent(this, new Uri("/F1App;component/Views/TeamsPage.xaml", UriKind.Relative));
        _viewModel = ((App)Application.Current).Services.GetRequiredService<TeamsViewModel>();
        DataContext = _viewModel;
        Loaded += TeamsPage_Loaded;
    }

    private async void TeamsPage_Loaded(object sender, RoutedEventArgs e)
    {
        await _viewModel.LoadAsync();
    }
}