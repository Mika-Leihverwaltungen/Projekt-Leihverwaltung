using System;
using System.Collections.Generic;
using System.Text;
using System.Data; // für Datatable ( das ist nur die Tabelle im Arbeitsspeicher, die wir mit SQL Server abgleichen können)
using MySql.Data.MySqlClient; // für MySQL Verbindung

namespace MikaLeihverwaltung
{
    class Datenbank
    {
        // Ich will die Datenbank verbindung in eine Klasse auslagern, damit der verbindungsstring ausgelagert ist.

        //Verbindungsstring zur Datenbank, die wir in jeder View verwenden können.
        private static readonly string connectionString = "Server = 192.168.75.1; Port=3306;Database=leihverwaltung;Uid=leihverwaltung_app;Pwd=admin;";

        // Eine neue geschlossene Verbindung zur Datenbank zurückgeben, die wir in jeder View verwenden können.
        public static MySqlConnection NewConnection ()
        {
            return new MySqlConnection(connectionString);           
        }
    }
}
