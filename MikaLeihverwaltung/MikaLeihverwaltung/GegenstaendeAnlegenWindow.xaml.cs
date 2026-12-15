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
using System.Windows.Shapes;
using Microsoft.Win32;
using System.IO;

namespace MikaLeihverwaltung
{
    /// <summary>
    /// Interaktionslogik für GegenstaendeAnlegenWindow.xaml
    /// </summary>
    public partial class GegenstaendeAnlegenWindow : Window
    {
        private byte[] GegenstandBildDaten;

        public GegenstaendeAnlegenWindow()
        {
            InitializeComponent();
        }

        private void BildAuswaehlenButton_Click(object sender, RoutedEventArgs e)
        {
           
            OpenFileDialog bildauswahl = new OpenFileDialog();
            bildauswahl.Filter = "Bilddateien (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            if (bildauswahl.ShowDialog() == true)
            {
                GegenstandBildDaten = File.ReadAllBytes(bildauswahl.FileName);

                BitmapImage bild = new BitmapImage();
                bild.BeginInit();
                bild.UriSource = new Uri(bildauswahl.FileName);
                bild.CacheOption = BitmapCacheOption.OnLoad;
                bild.EndInit();

                BildVorschau.Source = bild;

               

            }

            if (GegenstandBildDaten != null)
            {
                BildLoeschenButton.Visibility = Visibility.Visible;
            }
        }

        private void BildLoeschenButton_Click(object sender, RoutedEventArgs e)
        {
            GegenstandBildDaten = null;
            BildVorschau.Source = null;
            BildLoeschenButton.Visibility = Visibility.Collapsed;
        }
    }
}
