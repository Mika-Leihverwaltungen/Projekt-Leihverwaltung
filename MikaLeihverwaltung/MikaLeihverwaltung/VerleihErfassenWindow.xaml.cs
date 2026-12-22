using Google.Protobuf.Compiler;
using MySql.Data.MySqlClient;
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
using System.Windows.Shapes;

namespace MikaLeihverwaltung
{
    /// <summary>
    /// Interaktionslogik für VerleihErfassenWindow.xaml
    /// </summary>
    public partial class VerleihErfassenWindow : Window
    {
        public VerleihErfassenWindow()
        {
            InitializeComponent();
            ComboBoxenFuellen();
        }

        private void ComboBoxenFuellen()
        {
            using MySqlConnection conn = Datenbank.NewConnection();
            conn.Open();

            string sqlgegenstand = "SELECT bezeichnung FROM gegenstand";

            DataTable tabellegegenstand = new DataTable();
            MySqlDataAdapter adaptergegenstand = new MySqlDataAdapter(sqlgegenstand, conn);

            adaptergegenstand.Fill(tabellegegenstand);
            GegenstandBox.ItemsSource = tabellegegenstand.DefaultView;
            GegenstandBox.DisplayMemberPath = "bezeichnung";

            string sqlperson = "SELECT CONCAT(vorname, ' ', nachname) AS Name FROM person";

            DataTable tabelleperson = new DataTable();
            MySqlDataAdapter adapterperson = new MySqlDataAdapter(sqlperson, conn);

            adapterperson.Fill(tabelleperson);
            PersonenBox.ItemsSource = tabelleperson.DefaultView;
            PersonenBox.DisplayMemberPath = "Name";

        }

        private void VerleihErfassenButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Noch in Arbeit! :)");

        }
    }
}
