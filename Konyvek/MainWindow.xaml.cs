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
            kiiras();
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

        private void modositas(object sender, RoutedEventArgs e)
        {
            if(dataGrid.SelectedItem is Konyv selectedKonyv)
            {
                var k = dataGrid.SelectedItem as Konyv;

                selectedKonyv.cim = cim.Text;
                selectedKonyv.szerzok = new List<string>(szerzok.Text.Split(','));
                selectedKonyv.kiado = new Kiado(nev.Text, int.Parse(kiadas_ev.Text), orszag.Text);
                selectedKonyv.oldalszam = int.Parse(oldalszam.Text);
                selectedKonyv.kategoriak = new List<string>(kategoriak.Text.Split(','));
                selectedKonyv.ar = int.Parse(ar.Text);
                selectedKonyv.elkeszult = (bool)elkeszult.IsChecked;
                kiiras();
            }
        }

        private void Kivalasztas(object sender, SelectionChangedEventArgs e)
        {
            if(dataGrid.SelectedItem is Konyv selectedKonyv)
            {
                cim.Text = selectedKonyv.cim;
                szerzok.Text = string.Join(",", selectedKonyv.szerzok);
                nev.Text = selectedKonyv.kiado.nev;
                kiadas_ev.Text = selectedKonyv.kiado.kiadas_ev.ToString();
                orszag.Text = selectedKonyv.kiado.orszag;
                oldalszam.Text = selectedKonyv.oldalszam.ToString();
                kategoriak.Text = string.Join(",", selectedKonyv.kategoriak);
                ar.Text = selectedKonyv.ar.ToString();
                elkeszult.IsChecked = selectedKonyv.elkeszult;
            }
        }

        private void torles(object sender, RoutedEventArgs e)
        {
            if(dataGrid.SelectedItem is Konyv selectedKonyv)
            {
                konyvek.Remove(selectedKonyv);
                kiiras();
            }
        }
    }
}