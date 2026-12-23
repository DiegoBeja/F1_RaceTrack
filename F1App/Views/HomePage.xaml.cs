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

namespace F1App.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class HomePage : Page
{
    public HomePage()
    {
        InitializeComponent();
    }

    private void GoPilots_Click(Object sender, RoutedEventArgs e)
    {
        NavigationService.Navigate(new PilotsPage());
    }
}