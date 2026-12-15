# Projekt-Leihverwaltung

Desktop-Anwendung zum Verwalten von Gegenständen und deren Verleih, zum Beispiel für WGs, Vereine und Familien.

Projekt Leihverwaltung     | Team Mika

## Funktionen

- Gegenstände und Personen anlegen, bearbeiten, suchen und filtern [
- Gegenstände und Personen deaktivieren statt löschen (die Historie bleibt erhalten, später soll eine Funktion, dazu hinzugefügt werden)
- Verleih und Rückgabe erfassen
- Übersicht über offene und überfällige Leihen ( Mit Hinweis, dass sie Überfällig oder fällig sind)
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
   git clone https://github.com/Mika-Leihverwaltungen/Projekt-Leihverwaltung
   ```
   <!-- TODO: OBEN NOCH ALLES REINFÜGEN -->

2. Datenbank einrichten: Das SQL-Skript aus `[Noch NICHT VORHANDEN || Ordner, z. B. /db]` in MySQL ausführen.<!-- Müssen erstmal soweit kommen xD--> Oder im Treecom Netzwerk automatisch mit Start des Programms, keine Einrichtung notwendig.
3. Verbindungsdaten in der Konfigurationsdatei `[NOCH NICHT VORHANDEN || Dateiname]` eintragen.<!-- Müssen erstmal soweit kommen xD--> Falls teil der Treecom, keine Konfig derzeit nötig
4. Projekt in Visual Studio öffnen und starten. Derzeit noch über Visual Studio später, später Installationspaket ausführen und .exe Starten

## Testzugang

| Benutzername | Passwort |
|---|---|
| [admin] | [admin] |
| [testuser] | [password] |
<!-- TODO: HIER MÜSSEN WIR OBEN DEN TEST ACCOUNT HINZUFÜGEN -->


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

<!-- In Visual Studio: Menü *Test* → *Alle Tests ausführen*.  -->

## Dokumentation

- Entwicklungs- und Qualitätsplan: `[NOCH NICHTS VORHANDEN || Pfad in /docs]`
<!-- TODO: Muss noch ergänzt werden -->

- Benutzerhandbuch: `[NOCH NICHTS VORHANDEN || Pfad in /docs]`
<!-- TODO: hier auch noch ergänzen-->

## Team

Team Mika: Akarsu, Willenberg
