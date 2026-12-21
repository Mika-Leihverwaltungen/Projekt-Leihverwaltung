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
using MySql.Data.MySqlClient;
using MikaLeihverwaltung.Class;

namespace MikaLeihverwaltung
{
    /// <summary>
    /// Interaktionslogik für PersonenAnlegenWindow.xaml
    /// </summary>
    public partial class PersonenAnlegenWindow : Window
    {

        public Benutzer benutzerSession;

        public PersonenAnlegenWindow()
        {
            InitializeComponent();
        }

       private void PersonAnlegenButton_Click(object sender, RoutedEventArgs e)
        {
            using MySqlConnection conn = new MySqlConnection("Server=192.168.75.1;Port=3306;Database=leihverwaltung;Uid=leihverwaltung_app;Pwd=admin;");
            conn.Open();

            string vorname = PersonVornameBox.Text;
            string nachname = PersonNachnameBox.Text;
            string telefon = PersonTelNrBox.Text;
            string email = PersonEmailBox.Text;

            if (string.IsNullOrWhiteSpace(vorname) || string.IsNullOrWhiteSpace(nachname) || string.IsNullOrWhiteSpace(telefon) || string.IsNullOrWhiteSpace(email))// Überprüfung, ob alle benötigten Felder ausgefüllt sind
            {
                MessageBox.Show("Bitte füllen Sie alle Felder aus."); // wenn nicht, dann Fehlermeldung anzeigen und Methode beenden
                return;
            }

            else // wenn ja, geht es hier weiter
            {
                string sql = "INSERT INTO person (vorname, nachname, telefon, email) VALUES (@vorname, @nachname, @telefon, @email)";

                using MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@vorname", vorname);
                cmd.Parameters.AddWithValue("@nachname", nachname);
                cmd.Parameters.AddWithValue("@telefon", telefon);
                cmd.Parameters.AddWithValue("@email", email);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Person erfolgreich angelegt.");
                    this.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fehler beim Anlegen der Person: " + ex.Message);

                }

            }
        } 
    }
}
