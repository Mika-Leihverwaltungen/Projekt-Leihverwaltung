using System.Drawing;
using System.Windows;
using System.Windows.Media;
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
                ViewsGrid.CornerRadius = new CornerRadius(20, 0, 10, 20);
            }

            MainContent.Content = new DashboardView(); // Startansicht
            DashboardButton.Background = new SolidColorBrush(Colors.White);
        }

        // Klick-Methoden: jede zeigt ihre Ansicht im Inhaltsbereich
        private void DashboardButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new DashboardView();
            ButtonColorsReset();
            DashboardButton.Background = new SolidColorBrush(Colors.White);
        }

        private void KontenButton_Click(object sender, RoutedEventArgs e)
        {

            MainContent.Content = new KontenView();
            ButtonColorsReset(); // setzt die Hintergrundfarbe aller Buttons zurück
            KontenButton.Background = new SolidColorBrush(Colors.White);
        }

        private void VerleihButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new VerleihView();
            ButtonColorsReset(); // setzt die Hintergrundfarbe aller Buttons zurück
            VerleihButton.Background = new SolidColorBrush(Colors.White);
        }

        private void PersonenButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new PersonenView();
            ButtonColorsReset(); // setzt die Hintergrundfarbe aller Buttons zurück
            PersonenButton.Background = new SolidColorBrush(Colors.White);
        }

        private void GegenstaendeButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GegenstaendeView();
            ButtonColorsReset(); // setzt die Hintergrundfarbe aller Buttons zurück
            GegenstaendeButton.Background = new SolidColorBrush(Colors.White);
        }

        private void ButtonColorsReset()
        {
            // setzt die Hintergrundfarbe aller Buttons zurück
            DashboardButton.Background = new SolidColorBrush(Colors.LightGray);
            KontenButton.Background = new SolidColorBrush(Colors.LightGray);
            VerleihButton.Background = new SolidColorBrush(Colors.LightGray);
            PersonenButton.Background = new SolidColorBrush(Colors.LightGray);
            GegenstaendeButton.Background = new SolidColorBrush(Colors.LightGray);

        }

    }
}