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

namespace p3_ProgramReview;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void buttonMenuCombo_Click(object sender, RoutedEventArgs e)
    {
        ComboWindow combo = new ComboWindow(); // create window
        combo.ShowDialog(); // open window (modal)
    }

    private void buttonMenuCheck_Click(object sender, RoutedEventArgs e)
    {
        CheckWindow check = new CheckWindow(); // create window
        check.ShowDialog(); // open i
    }

    private void buttonMenuRadio_Click(object sender, RoutedEventArgs e)
    {
        RadioWindow radio = new RadioWindow(); // create window
        radio.ShowDialog(); // open it
    }

    private void buttonMenuList_Click(object sender, RoutedEventArgs e)
    {
        ListWindow list = new ListWindow(); // create window
        list.ShowDialog(); // open window
    }
}