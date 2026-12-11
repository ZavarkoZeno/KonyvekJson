using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Konyvek
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Konyv> konyvek = new List<Konyv>();
        public MainWindow()
        {
            InitializeComponent();
            Load();
        }

        private void Load()
        {
            string konyvekstring = File.ReadAllText("konyvek.json");

            konyvek = JsonSerializer.Deserialize<List<Konyv>>(konyvekstring);

            dataGrid.ItemsSource = konyvek;

        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            Konyv uj = new Konyv(
                cim: cim.Text,
                szerzok: new List<string>(szerzok.Text.Split(',')),
                kiado: new Kiado(nev.Text, int.Parse(kiadas_ev.Text), orszag.Text),
                oldalszam: int.Parse(oldalszam.Text),
                kategoriak: new List<string>(kategoriak.Text.Split(',')),
                ar: int.Parse(ar.Text),
                elkeszult: (bool)elkeszult.IsChecked
            );
            konyvek.Add(uj);
            dataGrid.Items.Refresh();
        }

        private void kiiras()
        {
            dataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajl = JsonSerializer.Serialize(konyvek);
            File.WriteAllText("konyvek.json", fajl);
        }
    }
}