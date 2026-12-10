
using System.Windows;

namespace Leihverwaltung_Mika
{
    /// <summary>
    /// Aktion für LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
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
            string passwort = txtRegisterPassword.Password;
            string passwortWiederholen = txtRepeatPassword.Password;

            // Überprüfen, ob beide Passwörter gleich sind.
            if (passwort != passwortWiederholen)
            {
                MessageBox.Show("Die Passwörter stimmen nicht überein!");
                return; // Die Methode wird hier beendet.
            }

            // Wenn beide Passwörter gleich sind:
            MessageBox.Show("Die Passwörter stimmen überein!");
        }
    }
}
