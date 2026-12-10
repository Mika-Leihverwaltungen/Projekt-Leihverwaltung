
using System.Windows;

namespace Leihverwaltung_Mika
{
    // Diese Klasse enthält die Programmierlogik des Registrierungsfensters.
    public partial class RegisterWindow : Window
    {
        // Konstruktor: Wird beim Öffnen des Fensters ausgeführt.
        public RegisterWindow()
        {
            InitializeComponent();
        }

        // Diese Methode wird beim Klick auf Registrieren ausgeführt.
        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            // Erstes Passwort auslesen.
            string passwort = txtRegisterPassword.Password;

            // Wiederholtes Passwort auslesen.
            string passwortWiederholen = txtRepeatPassword.Password;

            // Prüfen, ob beide Passwörter übereinstimmen.
            if (passwort != passwortWiederholen)
            {
                MessageBox.Show("Die Passwörter stimmen nicht überein!");
                return;
            }

            // Erfolgsmeldung anzeigen.
            MessageBox.Show("Die Passwörter stimmen überein!");
        }
    }
}

