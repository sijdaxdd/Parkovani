using Priklad1.Třídy;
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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Priklad1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
       List<Vozidlo> seznamVozidel;
        public MainWindow()
        {
            InitializeComponent();
            seznamVozidel = new List<Vozidlo>();
        }

        private void Pridat_Click(object sender, RoutedEventArgs e)
        {
           try
           { 
                int hodiny = int.Parse(HodinyText.Text);

                Vozidlo vozidlo;

                switch(TypCombo.SelectedIndex)
                {
                    case 0:
                        vozidlo = new Motocykl(hodiny);
     
                        break;
                    case 1:
                        vozidlo = new OsobniAutomobil(hodiny);
                       
                        break;
                    case 2:
                        vozidlo = new NakladniAutomobil(hodiny);
                        
                        break;
                    case 3:
                        vozidlo = new Elektromobil(hodiny);
                        break;
                    default:
                        throw new Exception("Vyberte druh vozidla.");
                }
                seznamVozidel.Add(vozidlo);
                ParkovaniList.Items.Add(vozidlo);
            }
           catch (Exception ex)
           {
               MessageBox.Show(ex.Message);
           }


        }

        private void Trzba_Click(object sender, RoutedEventArgs e)
        {
            decimal celkem = 0;

            foreach (Vozidlo vozidlo in seznamVozidel)
            {
                celkem += vozidlo.VypocetTrzby();
            }

            VysledekText.Text = $"Celková tržba: {celkem} Kč";
        }

        private void Draha_Click(object sender, RoutedEventArgs e)
        {
            int pocet = 0;

            foreach (Vozidlo vozidlo in seznamVozidel)
            {
                if (vozidlo.Cena > 100)
                {
                    pocet++;
                }
            }
            VysledekText.Text = $"Počet vozidel s cenou nad 100 Kč: {pocet}";
        }
    }
}