
using System.Windows;
using MikaLeihverwaltung;
using MySql.Data.MySqlClient; // MySQL-Bibliothek wird eingebunden, um mit der Datenbank zu kommunizieren. Wie bei Python, nur dass man hier die Bibliothek importiert, um MySQL zu nutzen.

namespace Leihverwaltung_Mika
{
    /// <summary>
    /// Aktion für LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private MySqlConnection conn = new MySqlConnection("Server=192.168.75.1;Port=3306;Database=leihverwaltung;Uid=leihverwaltung_app;Pwd=admin;");
        // Konstruktor vom Login-Fenster.
        // Dieser wird automatisch ausgeführt, wenn das Login-Fenster erstellt wird.
        // Snickers die tun was.
        // InitializeComponent() lädt das Design aus der LoginWindow.xaml-Datei.
        // Dadurch werden alle Buttons, Textfelder, Farben und anderen Elemente
        // angezeigt und mit dem C#-Code verbunden.
        public LoginWindow()
        {
            InitializeComponent();
        }

        // Funktion beim klicken, damit er das Fenster für Registrierungen öffnet
        private void btnOpenRegister_Click(object sender, RoutedEventArgs e)
        {
            //      ALTES FENSTER MODELL
            //          Neues Fenster für die Registrierung wird hier erstellt
            //          RegisterWindow registerWindow = new RegisterWindow()
            //          Was jetzt angezeigt werden soll.
            //          registerWindow.Show();
            //      ALTES FENSTER MODELL

            LoginGrid.Visibility = Visibility.Collapsed; // Das Login-Fenster wird ausgeblendet.
            // LOginGrid ist der anmelde Bereich
            // Visibilty sichbarkeit und Collapesd ausgebelendet
            RegisterGrid.Visibility = Visibility.Visible; // Das Registrierungsfenster wird eingeblendet.
            //Login wird ausgeblendet, registrierung eingeblendet, jetzt aber im selben Fenster, nicht wie davor neues Fenster.
        }

        private void btnBackToLogin_Click(object sender, RoutedEventArgs e)
        {
            // Registrierungsfenster ausblenden und Login-Fenster wieder einblenden
            RegisterGrid.Visibility = Visibility.Collapsed; // Das Registrierungsfenster wird ausgeblendet.
            LoginGrid.Visibility = Visibility.Visible; // Das Login-Fenster wird wieder eingeblendet.
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            // Die eingegebenen Passwörter werden aus den Feldern geholt.
            string name = txtRegisterUsername.Text;
            string passwort = txtRegisterPassword.Password;
            string passwortWiederholen = txtRepeatPassword.Password; // vergleich der Passwörter, ob sie gleich sind, wenn nicht dann Fehlermeldung.

            // Überprüfen, ob beide Passwörter gleich sind.
            if (passwort != passwortWiederholen)
            {
                MessageBox.Show("Die Passwörter stimmen nicht überein!");
                return; // Die Methode wird hier beendet.
            }
            string passwort_hash = BCrypt.Net.BCrypt.HashPassword(passwort); // Passwort wird gehasht, um es sicher in der Datenbank zu speichern.

            try
            {
                // Wenn beide Passwörter gleich sind:
                conn.Open(); // Verbindung zur Datenbandk wird geöffnet.
                // SQL-Befehl, um den neuen Benutzer in die Datenbank einzufügen.
                MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO benutzer(benutzername, passwort_hash) VALUES (@benutzername, @passwort_hash)", conn);
                cmd.Parameters.AddWithValue("@benutzername", name);
                cmd.Parameters.AddWithValue("@passwort_hash", passwort_hash);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Der Benutzer wurde erfolgreich registriert!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Registrieren des Benutzers: " + ex.Message); // die fehler Meldung wird in einer MessageBox angezeigt, falls etwas schief geht. also die fehlermeldung, die eigentlich in der Konsole angezeigt wird, wird hier in einer MessageBox angezeigt, damit der Benutzer es sieht.
            }

            finally
            {
                conn.Close(); // Verbindung zur Datenbank wird geschlossen.
            }

        }
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string name = txtUsername.Text;
            string passwort = txtPassword.Password;
            try
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT passwort_hash FROM benutzer WHERE benutzername = @benutzername", conn);
                cmd.Parameters.AddWithValue("@benutzername", name);
                var result = cmd.ExecuteScalar();
                if (result != null && BCrypt.Net.BCrypt.Verify(passwort, result.ToString()))
                {
                    MessageBox.Show("Login erfolgreich!");

                    // Hier können Sie den Code hinzufügen, um das Hauptfenster zu öffnen.
                    MainMenuWindow mainMenuWindow = new MainMenuWindow();
                    mainMenuWindow.Show();
                    this.Close(); // Schließt das Login-Fenster nach erfolgreichem Login.
                }
                else
                {
                    MessageBox.Show("Ungültiger Benutzername oder Passwort!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Einloggen: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        } // schließt die Methode btnLogin_Click
    } // schließt die Klasse LoginWindow
}// schließt den namespace 