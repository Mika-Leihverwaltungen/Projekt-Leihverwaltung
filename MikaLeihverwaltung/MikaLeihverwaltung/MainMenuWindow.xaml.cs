using System.Windows;
using MikaLeihverwaltung.Class;  // für die Klasse Benutzer
using MikaLeihverwaltung.Views;  // für die Ansichten

namespace MikaLeihverwaltung
{
    public partial class MainMenuWindow : Window
    {
        // bekommt beim Öffnen den eingeloggten Benutzer vom Login
        public MainMenuWindow(Benutzer benutzerSession)
        {
            InitializeComponent(); // lädt die Oberfläche, muss zuerst kommen

            // alle außer Admins sehen den Konten-Button nicht (Groß/klein egal)
            if (!string.Equals(benutzerSession.Rolle, "admin", StringComparison.OrdinalIgnoreCase))
            {
                KontenButton.Visibility = Visibility.Collapsed;
            }

            MainContent.Content = new DashboardView(); // Startansicht
        }

        // Klick-Methoden: jede zeigt ihre Ansicht im Inhaltsbereich
        private void DashboardButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new DashboardView();
        }

        private void KontenButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new KontenView();
        }

        private void VerleihButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new VerleihView();
        }

        private void PersonenButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new PersonenView();
        }

        private void GegenstaendeButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GegenstaendeView();
        }

    }
}