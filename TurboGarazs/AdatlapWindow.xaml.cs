using System.Windows;
using TurboGarazs.Models;

namespace TurboGarazs
{
    public partial class AdatlapWindow : Window
    {
        private readonly Jarmu jarmu;

        public AdatlapWindow(Jarmu jarmu)
        {
            InitializeComponent();
            this.jarmu = jarmu;
            nevtxt.Text = jarmu.Nev;
            tipustxt.Text = jarmu.GetType().Name;
            sebessegtxt.Text = jarmu.Sebesseg.ToString();
            allapottxt.Text = jarmu.Allapot.ToString();
            ponttxt.Text = jarmu.Pont.ToString();
            // TODO (4. feladat): írd ki a jarmu adatait az
            // általad létrehozott TextBlock vezérlőkbe!
        }

        private void Bezar_Click(object sender, RoutedEventArgs e)
        {
            Close();
            // TODO (4. feladat): zárd be ezt az ablakot!
        }
    }
}
