using MikaLeihverwaltung.Class;
using MikaLeihverwaltung.Views;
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

namespace MikaLeihverwaltung
{
    /// <summary>
    /// Interaktionslogik für MainMenuWindow.xaml
    /// </summary>
    public partial class MainMenuWindow : Window
    {
        public MainMenuWindow(Benutzer benutzerSession)
        {
            InitializeComponent();

            MainContent.Content = new DashboardView(); // Standardmäßig wird die DashboardView beim Start des Programms angezeigt
        }

        private void GegenstaendeButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GegenstaendeView();
        }

        private void KontenButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new KontenView();
        }

        private void PersonenButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new PersonenView();
        }

        private void VerleihButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new VerleihView();
        }

        private void DashboardButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new DashboardView();
        }
    }
}
