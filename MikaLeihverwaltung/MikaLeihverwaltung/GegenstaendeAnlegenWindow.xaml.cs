using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.NetworkInformation;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using MySql.Data.MySqlClient;
using System.Data;

namespace MikaLeihverwaltung
{
    /// <summary>
    /// Interaktionslogik für GegenstaendeAnlegenWindow.xaml
    /// </summary>
    public partial class GegenstaendeAnlegenWindow : Window
    {
        private byte[] GegenstandBildDaten;

        public GegenstaendeAnlegenWindow() // bei Laden des Fensters
        {
            InitializeComponent();
            KategorienLaden();
        }

        private void KategorienLaden() // Funktion zum Laden der Kategorien aus der Datenbank und Anzeigen in der ComboBox
        {
            using MySqlConnection conn = new MySqlConnection("Server=192.168.75.1;Port=3306;Database=leihverwaltung;Uid=leihverwaltung_app;Pwd=admin;");
            conn.Open();

            string sql = "SELECT bezeichnung FROM zustand"; 

            DataTable tabelle = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);

            adapter.Fill(tabelle);

            GegenstandZustandBox.ItemsSource = tabelle.DefaultView;
            GegenstandZustandBox.DisplayMemberPath = "bezeichnung";
            GegenstandZustandBox.SelectedValuePath = "bezeichnung";

        }

        private void BildAuswaehlenButton_Click(object sender, RoutedEventArgs e) // Event für XAML-Button, um ein Bild auszuwählen und in der Vorschau anzuzeigen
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

        private void BildLoeschenButton_Click(object sender, RoutedEventArgs e) // Event für XAML-Button, um das ausgewählte Bild zu löschen und die Vorschau zurückzusetzen
        {
            GegenstandBildDaten = null;
            BildVorschau.Source = null;
            BildLoeschenButton.Visibility = Visibility.Collapsed;
        }

        private void GegenstandAnlegenButton_Click(object sender, RoutedEventArgs e) // Event für XAML-Button, um einen neuen Gegenstand in der Datenbank anzulegen
        {
            using MySqlConnection conn = new MySqlConnection("Server=192.168.75.1;Port=3306;Database=leihverwaltung;Uid=leihverwaltung_app;Pwd=admin;");
            conn.Open();

            string bezeichnung = GegenstandBezeichnungBox.Text;
            string kategorie = GegenstandKategorieBox.Text;
            string zustand = GegenstandZustandBox.SelectedValue?.ToString();

            if (string.IsNullOrWhiteSpace(bezeichnung) || string.IsNullOrWhiteSpace(kategorie) || string.IsNullOrWhiteSpace(zustand)) // Überprüfung, ob alle benötigten Felder ausgefüllt sind
            {
                MessageBox.Show("Bitte füllen Sie alle Felder aus."); // wenn nicht, dann Fehlermeldung anzeigen und Methode beenden
                return;
            }

            else
            {
                if (GegenstandBildDaten == null) // Überprüfung, ob ein Bild ausgewählt wurde, dann wird es nicht in die Datenbank eingefügt.
                {
                    string sql = "INSERT INTO gegenstand (bezeichnung, kategorie, zustand) VALUES (@bezeichnung, @kategorie, @zustand)"; // SQL-Abfrage zum Einfügen eines neuen Gegenstands in die Datenbank
                    using MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@bezeichnung", bezeichnung);
                    cmd.Parameters.AddWithValue("@kategorie", kategorie);
                    cmd.Parameters.AddWithValue("@zustand", zustand); // "Aktiv" wird standardmäßig auf 1 gesetzt, SQL-Spalte steht auf "Default True", muss daher nicht angegeben werden
                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Gegenstand erfolgreich angelegt.");
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Fehler beim Anlegen des Gegenstands: " + ex.Message);
                    }
                }

                else // wenn ein Bild ausgewählt wurde, dann wird es in die Datenbank eingefügt.
                {
                    string sql = "INSERT INTO gegenstand (bezeichnung, kategorie, zustand, foto) VALUES (@bezeichnung, @kategorie, @zustand, @foto)"; // SQL-Abfrage zum Einfügen eines neuen Gegenstands in die Datenbank
                    using MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@bezeichnung", bezeichnung);
                    cmd.Parameters.AddWithValue("@kategorie", kategorie);
                    cmd.Parameters.AddWithValue("@zustand", zustand);
                    cmd.Parameters.AddWithValue("@foto", GegenstandBildDaten); // "Aktiv" wird standardmäßig auf 1 gesetzt, SQL-Spalte steht auf "Default True", muss daher nicht angegeben werden
                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Gegenstand erfolgreich angelegt.");
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Fehler beim Anlegen des Gegenstands: " + ex.Message);
                    }

                }

            }

        }
    }
}
