using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using F1App.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace F1App.Views;

public partial class SchedulePage : Page
{
    private readonly ScheduleViewModel _viewModel;
    private UniformGrid? _cardsPanel;

    public SchedulePage()
    {
        InitializeComponent();
        _viewModel = ((App)Application.Current).Services.GetRequiredService<ScheduleViewModel>();
        DataContext = _viewModel;
        Loaded += Schedule_Loaded;
    }

    private async void Schedule_Loaded(object sender, RoutedEventArgs e)
    {
        await _viewModel.LoadAsync();
    }

    private void CardsPanel_Loaded(object sender, RoutedEventArgs e)
    {
        _cardsPanel = sender as UniformGrid;
        UpdateCardColumns();
    }

    private void CardsScrollViewer_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        UpdateCardColumns();
    }

    private void UpdateCardColumns()
    {
        if (_cardsPanel == null)
            return;

        double availableWidth = CardsScrollViewer.ViewportWidth;
        if (availableWidth <= 0)
            availableWidth = CardsScrollViewer.ActualWidth;

        int columns = Math.Max(1, (int)(availableWidth / 300));
        if (_cardsPanel.Columns != columns)
            _cardsPanel.Columns = columns;
    }
}