using System.Text;
using System.Windows;
using System.Windows.Controls;
using F1App.Views;

namespace F1App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ContentView.Navigate(new HomePage());
    }

    private void Home_Click(object sender, RoutedEventArgs e)
    {
        ContentView.Navigate(new HomePage());
    }

    private void Pilots_Click(object sender, RoutedEventArgs e)
    {
        ContentView.Navigate(new PilotsPage());
    }

    private void Teams_Click(object sender, RoutedEventArgs e)
    {
        ContentView.Navigate(new TeamsPage());
    }

    private void Schedule_Click(object sender, RoutedEventArgs e)
    {
        ContentView.Navigate(new SchedulePage());
    }

    private void RaceViewer_Click(object sender, RoutedEventArgs e)
    {
        ContentView.Navigate(new RaceViewer());
    }

    private void Nav_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not RadioButton rb || rb.Tag is not string target) return;

        Page page = target switch
        {
            "Home" => new Views.HomePage(),
            "Pilots" => new Views.PilotsPage(),
            "Teams" => new Views.TeamsPage(),
            "Schedule" => new Views.SchedulePage(),
            "RaceViewer" => new Views.RaceViewer(),
            _ => new Views.HomePage()
        };

        ContentView.Navigate(page);
    }
}