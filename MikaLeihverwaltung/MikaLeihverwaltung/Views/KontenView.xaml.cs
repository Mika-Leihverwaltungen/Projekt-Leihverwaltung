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
           // LadeKonten(); // Hier der Aufruf

        }

    }
}
