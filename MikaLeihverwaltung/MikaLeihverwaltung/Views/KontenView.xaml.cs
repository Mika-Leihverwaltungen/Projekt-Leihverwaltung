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
using System.Data; // für Datatable ( das ist nur die Tabelle im Arbeitsspeicher, die wir mit SQL Server abgleichen können)
using MySql.Data.MySqlClient; // für MySQL Verbindung

namespace MikaLeihverwaltung.Views
{
    /// <summary>
    /// Interaktionslogik für KontenView.xaml
    /// </summary>
    public partial class KontenView : UserControl
    {
        private MySqlConnection conn = new MySqlConnection("Server = 192.168.75.1; Port=3306;Database=leihverwaltung;Uid=leihverwaltung_app;Pwd=admin;");
        public KontenView()
        {
            InitializeComponent();
           LadeKonten(); // Hier der Aufruf zum füllen der Tabelle 
            
        }
        private void LadeKonten()
        {
            try
            {
                // Abfrage: welche Spalten wir brauchen (ohne passwort_hash)
                MySqlDataAdapter adapter = new MySqlDataAdapter("SELECT id, benutzername, rolle, status FROM benutzer", conn);

                // Leere Tabelle im Arbeitsspeicher
                DataTable tabelle = new DataTable();

                // Daten holen (öffnet und schließt die Verbindung selbst)
                adapter.Fill(tabelle);

                // Ergebnis im DataGrid anzeigen
                KontenDataGrid.ItemsSource = tabelle.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Laden der Konten: " + ex.Message);
            }
            finally
            {
                conn.Close(); // Schließt die Verbindung zur Datenbank
            }
        }
        //        private void btnLogin_Click(object sender, RoutedEventArgs e) zu Testzwecken, um zu sehen, ob die Datenbankverbindung funktioniert.
        private void btnAktiv_Click(object sender, RoutedEventArgs e)
        {
            if (KontenDataGrid.SelectedItem is DataRowView selectedRow)
            //Überprüfen ob eine Zeile angewählt ist, Wenn Ja heißt sie selectedRow und ist vom Typ DataRowView, also eine Zeile aus der Tabelle, die wir im Arbeitsspeicher haben.
            {
                int benutzerId = Convert.ToInt32(selectedRow["id"]);
                // Nimmt die Benutzer ID aus der ausgewählten Zeile und wandelt sie in einen Int32 um, damit wir sie für die Datenbankabfrage verwenden können.
                string aktuellerStatus = selectedRow["status"].ToString();
                // Jetzt wirds Wild! Das ist einfach nur ein If-Else in einer Zeile, xD 
                // string neuerStatus = aktuellerStatus == "aktiv" ? "inaktiv" : "aktiv"; // erstmal auskommentiert, weil wir nur aktivieren wollen, nicht deaktivieren.
                string neuerStatus = "aktiv"; // Für das Aktivieren
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand("UPDATE benutzer SET status = @neuerStatus WHERE id = @benutzerId", conn);
                    cmd.Parameters.AddWithValue("@neuerStatus", neuerStatus);
                    cmd.Parameters.AddWithValue("@benutzerId", benutzerId);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show($"Der Status des Benutzers wurde auf '{neuerStatus}' geändert.");
                    LadeKonten(); // Refresh the DataGrid
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fehler beim Ändern des Status: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
            else
            {
                MessageBox.Show("Bitte wählen Sie ein Konto aus der Liste aus.");
            }
        }
        private void KontenSuchButton_Click(object sender, RoutedEventArgs e)
        {
            // Suchlogik hier
            // string suchtext = KontenSucheBox.Text.Trim(); // Trim entfernt leerzeichen am Anfang und Ende des Suchtextes //.Text
            MessageBox.Show ("Suchfunktion ist in HODEN"); // Massagebox ist ein Textblock, der unten im Fenster angezeigt wird. Also eine Art Statusleiste, die dem Benutzer sagt, was gerade passiert. Also eine Art Feedback an den Benutzer.
        }
        private void btnDeaktiv_Click(object sender, RoutedEventArgs e)
        {
            if (KontenDataGrid.SelectedItem is DataRowView selectedRow)
            //Überprüfen ob eine Zeile angewählt ist, Wenn Ja heißt sie selectedRow und ist vom Typ DataRowView, also eine Zeile aus der Tabelle, die wir im Arbeitsspeicher haben.
            {
                int benutzerId = Convert.ToInt32(selectedRow["id"]);
                // Nimmt die Benutzer ID aus der ausgewählten Zeile und wandelt sie in einen Int32 um, damit wir sie für die Datenbankabfrage verwenden können.
                string aktuellerStatus = selectedRow["status"].ToString();
                // Jetzt wirds Wild! Das ist einfach nur ein If-Else in einer Zeile, xD 
                // string neuerStatus = aktuellerStatus == "aktiv" ? "inaktiv" : "aktiv"; // erstmal auskommentiert, weil wir nur aktivieren wollen, nicht deaktivieren.
                string neuerStatus = "inaktiv"; // Für das Aktivieren
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand("UPDATE benutzer SET status = @neuerStatus WHERE id = @benutzerId", conn);
                    cmd.Parameters.AddWithValue("@neuerStatus", neuerStatus);
                    cmd.Parameters.AddWithValue("@benutzerId", benutzerId);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show($"Der Status des Benutzers wurde auf '{neuerStatus}' geändert.");
                    LadeKonten(); // Refresh the DataGrid
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fehler beim Ändern des Status: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
            else
            {
                MessageBox.Show("Bitte wählen Sie ein Konto aus der Liste aus.");
            }
        }
        private void btnLoeschen_Click(object sender, RoutedEventArgs e)
        {
            if (KontenDataGrid.SelectedItem is DataRowView selectedRow)
            //Überprüfen ob eine Zeile angewählt ist, Wenn Ja heißt sie selectedRow und ist vom Typ DataRowView, also eine Zeile aus der Tabelle, die wir im Arbeitsspeicher haben.
            {
                int benutzerId = Convert.ToInt32(selectedRow["id"]);
                // Nimmt die Benutzer ID aus der ausgewählten Zeile und wandelt sie in einen Int32 um, damit wir sie für die Datenbankabfrage verwenden können.
                if (benutzerId == 1)
                {
                    MessageBox.Show($"So Läuft der Hase nicht!");
                return;
                }
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand("DELETE FROM benutzer WHERE id = @benutzerId", conn);
                    cmd.Parameters.AddWithValue("@benutzerId", benutzerId);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show($"Konto wurde gelöscht!");
                    LadeKonten(); // Refresh the DataGrid
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fehler beim Löschen " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
            else
            {
                MessageBox.Show("Bitte wählen Sie ein Konto aus der Liste aus.");
            }
        }

        private void KontenSucheBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }


}
