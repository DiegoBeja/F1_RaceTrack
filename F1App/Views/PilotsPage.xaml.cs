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
public partial class PilotsPage : Page
{
    private readonly OpenF1Service _f1Service = new OpenF1Service();
    public PilotsPage()
    {
        InitializeComponent();
        Loaded += PilotsPage_Loaded;
    }

    private async void PilotsPage_Loaded(object sender, RoutedEventArgs e)
    {
        var drivers = await _f1Service.GetDriversAsync(9158);
        if (drivers.Count > 0)
        {
            MessageBox.Show($"¡Éxito! Se cargaron {drivers.Count} pilotos. El primero es: {drivers[0].FullName} ({drivers[0].TeamName})");
        }
    }
}