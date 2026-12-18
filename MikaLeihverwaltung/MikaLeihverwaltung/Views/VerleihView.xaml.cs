using System;
using System.Collections.Generic;
using System.Data;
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
using MySql.Data.MySqlClient;

namespace MikaLeihverwaltung.Views
{
    /// <summary>
    /// Interaktionslogik für VerleihView.xaml
    /// </summary>
    public partial class VerleihView : UserControl
    {
        public VerleihView()
        {
            InitializeComponent();
        }

        private void VerleihErfassenButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Noch in Arbeit! :)");
        }

        private void VerleihtabelleAnzeigen()
        {
            using MySqlConnection conn = new MySqlConnection("Server=192.168.75.1;Port=3306;Database=leihverwaltung;Uid=leihverwaltung_app;Pwd=admin;");
            conn.Open();
            DataTable tabelle = new DataTable();

            string sql = "SELECT * FROM verleih"; // SQL-Abfrage, um alle Gegenstände aus der Datenbank abzurufen

            MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
            adapter.Fill(tabelle);
            VerleihGrid.ItemsSource = tabelle.DefaultView;
        }

        private void RueckgabeErfassenButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Noch in Arbeit! :)");
        }

        private void RueckgabefristAendernButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Noch in Arbeit! :)");
        }

        private void VerleihGrid_Doubleclick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Noch in Arbeit! :)");
        }
    }
}
