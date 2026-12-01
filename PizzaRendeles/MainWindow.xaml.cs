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

namespace PizzaRendeles
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<string> teszta = new List<string>() { "Vékony", "Normál", "Vastag", "Extra Vastag" };
        List<string> pizzak = new List<string>() { "Sonkás", "Gombás", "Margaréta", "Magyaros", "Húsimádó"};
        public MainWindow()
        {
            InitializeComponent();
            lbox_teszta.ItemsSource = teszta;


        }

        private void btn_rendeles_Click(object sender, RoutedEventArgs e)
        {
            string pizza = "Nincs kiválasztva";
            if(lbox_pizzak.SelectedItem != null)
            {
                pizza = lbox_pizzak.SelectedItem.ToString()!;
            }

            string teszta = "Nincs kiválasztva";
            if(lbox_teszta.SelectedItem != null)
            {
                teszta = lbox_teszta.SelectedItem.ToString()!;
            }

            string meret = "Nincs kiválasztva";

            if(cbox_pizzaMeret.SelectedItem != null)
            {
                meret = cbox_pizzaMeret.SelectedItem.ToString()!;
            }

            List<string> feletek = new List<string>();

            if (cb_sajt.IsChecked == true)
            {
                feletek.Add("Sajt");
            }
            if (cb_sonka.IsChecked == true)
            {
                feletek.Add("Sonka");

            }
            if (cb_gomba.IsChecked == true)
            {
                feletek.Add("Gomba");
            }
            if (cb_kukorica.IsChecked == true)
            {
                feletek.Add("Kukorica");
            }
            if (cb_olivabogyo.IsChecked == true)
            {
                feletek.Add("Oliva Bogyó");
            }
            if (cb_bacon.IsChecked == true)
            {
                feletek.Add("Bacon");
            }
            if (cb_lilahagyma.IsChecked == true)
            {
                feletek.Add("Lilahagyma");
            }
            if (cb_csirke.IsChecked == true)
            {
                feletek.Add("Csirke");
            }

            string feltetek_egybe = feletek.Count > 0 ? string.Join(",", feletek) : "Feltét nélkül";
            string atvetel = (rb_hazhoz.IsChecked == true) ? "Házhozszállítás" : "Személyes átvétel";

            tb_eredmeny.Text = $"Rendelés összefoglalás:\nTészta:{teszta}\nMéret: {meret}\nFeltetétek: {feltetek_egybe}\nÁtvétel: {atvetel}";

            Pizza p = new Pizza(pizza, teszta, meret, feltetek_egybe, atvetel);

        }
    }
}