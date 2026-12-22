using System;
using System.Collections.Generic;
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

namespace MikaLeihverwaltung.Views
{
    /// <summary>
    /// Interaktionslogik für DashboardView.xaml
    /// </summary>
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();
            SetBegruessung();
            SetUserGrid();
            DashboardTabellenFuellen();
        }

        public void SetBegruessung()
        {
            TimeOnly now = TimeOnly.FromDateTime(DateTime.Now);
            TimeOnly morgens = new TimeOnly(6, 0);
            TimeOnly mittags = new TimeOnly(11, 0);
            TimeOnly nachmittags = new TimeOnly(14, 0);
            TimeOnly abends = new TimeOnly(18, 0);
            TimeOnly nachts = new TimeOnly(22, 0);
            string begruessung;

            if (now > morgens && now < mittags)
            {
                begruessung = "Guten Morgen! Wollen wir in den Tag starten?";
            }
            else if (now > mittags && now < nachmittags)
            {
                begruessung = "Mahlzeit! Was möchtest du tun?";
            }
            else if (now > nachmittags && now < abends)
            {
                begruessung = "Guten Tag! Was möchtest du tun?";
            }
            else if (now > abends && now < nachts)
            {
                begruessung = "Guten Abend! Was möchtest du tun?";
            }
            else
            {
                begruessung = "Na, noch wach? Wollen wir noch etwas eintragen?";
            }

            BegruessungBlock.Text = begruessung;
         
        }

        public void SetUserGrid()
        {

        }

        public void DashboardTabellenFuellen()
        {

        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Noch in Arbeit! :)");
        }
    }
}
