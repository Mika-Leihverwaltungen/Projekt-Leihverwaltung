# Projekt-Leihverwaltung

Desktop-Anwendung zum Verwalten von Gegenständen und deren Verleih, zum Beispiel für WGs, Vereine und Familien.

Projekt Leihverwaltung     | Team Mika

## Funktionen

- Gegenstände und Personen anlegen, bearbeiten, suchen und filtern
- Gegenstände und Personen deaktivieren statt löschen (die Historie bleibt erhalten, später soll eine Funktion, dazu hinzugefügt werden)
- Verleih und Rückgabe erfassen
- Übersicht über offene und überfällige Leihen ( Mit Hinweis, dass sie Überfälliug oder fällig sind)
  <!-- sollte passen oder? -->

## Technik

| Bereich | Werkzeuge |
|---|---|
| Programmiersprache | C# |
| Oberfläche | WPF (.NET 10) | XAML
| Entwicklung | Visual Studio und JetBrains Rider |
| Datenbank | MySQL (auf einer Ubuntu-VM) |
| Versionsverwaltung | GitHub | <!-- Ja hier halt ne-->
| Tests | MSTest, .NET Analyzer | <!-- lasse ich erstmal so stehen, ob wir das übernehmen ist ne andere Sache-->

## Voraussetzungen

- Windows-PC mit .NET 10
- Visual Studio oder Rider
- Zugang zur MySQL-Datenbank (Netz: [treecom.local])

## Installation und Start

1. Repository klonen:
   ```bash 
   git clone [Repository-URL] (https://github.com/Mika-Leihverwaltungen/Projekt-Leihverwaltung)
   ```
   <!-- TODO: OBEN NOCH ALLES REINFÜGEN -->

2. Datenbank einrichten: Das SQL-Skript aus `[Ordner, z. B. /db]` in MySQL ausführen.<!-- Müssen erstmal soweit kommen xD-->
3. Verbindungsdaten in der Konfigurationsdatei `[Dateiname]` eintragen.<!-- Müssen erstmal soweit kommen xD-->
4. Projekt in Visual Studio öffnen und starten.

## Testzugang

| Benutzername | Passwort |
|---|---|
| [testuser] | [testpasswort] |
<!-- TODO: HIER MÜSSEN WIR OBEN DEN TEST ACCOUNT HINZUFÜGEN -->


Nur Testdaten verwenden. Keine echten Passwörter ins Repository!

## Projektstruktur

```
/src      Quellcode der Anwendung // steht für sourcecode
/db       Datenbankskript         // Datenbank daten bzw. nur die struktur 
/tests    Automatische Tests      // wenn wir soweit sind die TEsts etc
/docs     Dokumentation (Entwicklungs- und Qualitätsplan, Handbücher)

```
<!-- /src      Quellcode der Anwendung // steht für sourcecode  -->
<!-- /db       Datenbankskript         // Datenbank daten bzw. nur die struktur  -->
<!-- /tests    Automatische Tests      // wenn wir soweit sind die TEsts etc -->
<!-- /docs     Dokumentation (Entwicklungs- und Qualitätsplan, Handbücher) -->

<!-- TODO: OBEN NIOCH ERSETZTEN WENN SOWEIT  -->
<!-- TODO: Soll nur ne Grobe Struktur sein -->

## Tests ausführen

In Visual Studio: Menü *Test* → *Alle Tests ausführen*.

## Dokumentation

- Entwicklungs- und Qualitätsplan: `[Pfad in /docs]`
<!-- TODO: Muss noch ergänzt werden -->

- Benutzerhandbuch: `[Pfad in /docs]`
<!-- TODO: hier auch noch ergänzen-->

## Team

Team Mika: Akarsu, Willenberg
