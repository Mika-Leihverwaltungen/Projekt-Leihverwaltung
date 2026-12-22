using Org.BouncyCastle.Asn1.Mozilla;
using System;
using System.Collections.Generic;
using System.Text;

namespace MikaLeihverwaltung.Class
{
    public class Benutzer // Diese Klasse ist für die Benutzerverwaltung, um zu wissen welcher Benutzer angemeldet ist und welche Rolle er hat.
    {
        public int ID { get; set; } // ID für das Dashboard, um zu wissen welcher Benutzer angemeldet ist
        public string Rolle { get; set; } // Rolle für admin oder verleieher

        public Benutzer(int ID, string Rolle) // Konstruktor für die Benutzerklasse
        {
            this.ID = ID; //this.ID = ID; // Setzen der ID und Rolle für den Benutzer ich gehe quasi einen Schritt zurück und sage, dass die ID des Benutzers die ID ist, die ich übergeben habe.
            this.Rolle = Rolle; // Setzen der ID und Rolle für den Benutzer
        }
    }
}
