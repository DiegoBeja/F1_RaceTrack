using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using F1App.Services;

namespace F1App.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class HomePage : Page
{
    private readonly OpenF1Service _f1Service = new OpenF1Service();
    public HomePage()
    {
        InitializeComponent();
        Loaded += HomePage_Loaded;
    }

    private async void HomePage_Loaded(object sender, RoutedEventArgs e)
    {
        // 1. Siguiente carrera
        var nextRace = await _f1Service.GetNextRaceAsync(2026);
        if (nextRace != null)
        {
            NextRaceNameText.Text = nextRace.MeetingName;
            NextCircuitText.Text = nextRace.CircuitShortName;
            NextDateText.Text = nextRace.DateStart.ToLocalTime().ToString("dd MMM - HH:mm");
        }
        else
        {
            NextRaceNameText.Text = "Temporada finalizada";
            NextCircuitText.Text = "Sin carreras próximas este año";
            NextDateText.Text = "-";
        }

        // 2. Tablas de puntos (usando el session_key de una carrera)
        int raceSessionKey = 9839;
        DriversStandingsList.ItemsSource = await _f1Service.GetDriverStandingsAsync(raceSessionKey);
        ConstructorsStandingsList.ItemsSource = await _f1Service.GetTeamStandingsAsync(raceSessionKey);
    }
    private void GoPilots_Click(Object sender, RoutedEventArgs e)
    {
        NavigationService?.Navigate(new PilotsPage());
    }
}