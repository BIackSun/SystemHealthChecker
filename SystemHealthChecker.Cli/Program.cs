// Macht Klassen und Typen aus diesem Namensraum hier nutzbar, ohne den vollen Namen auszuschreiben.
using SystemHealthChecker.Cli.Checks;
using SystemHealthChecker.Cli.Models;

// Legt als string fest, welches Laufwerk geprueft werden soll (hier C:\); soll spueter flexibel/variabel sein.(Aenderung)
Console.WriteLine("Bitte beschreib mir den Ordnerpfad");

string? ordner_pfad = Console.ReadLine();

// Null-sicher bereinigen, bevor Laenge oder Zeichen geprueft werden.
string bereinigt = (ordner_pfad ?? string.Empty).Trim().ToUpperInvariant();
Console.WriteLine("Pfad angabe ist bereinigt");

// Prueft in einem Schritt, ob genau ein Buchstabe eingegeben wurde (kein IndexOutOfRange bei leerer Eingabe).
bool istLaufwerksBuchstabe = bereinigt.Length == 1 && char.IsLetter(bereinigt[0]);



if (!istLaufwerksBuchstabe)
{
    Console.WriteLine("Fehler: Eingabe ist leer, kein einzelner Buchstabe oder enthaelt nur Leerzeichen. Laufwerk C: wird verwendet.");
    bereinigt = "C";
}

string driveName = $"{bereinigt}:\\";
double minFreeDiskPercent = 15.0;

//Erstellt ein Objekt von der Klasse CheckResultItem mit dem Namen result.
// Dafuer werden zwei Uebergabewerte (driveName und minFreeDiskPercent) an DiskCheck.Run Uebergeben, und in result wird das fertige Ergebnis fuer spaeter gespeichert.
CheckResultItem result = DiskCheck.Run(driveName, minFreeDiskPercent);

// Gibt das Ergebnis aus result in der Konsole aus: Status, Kategorie, Name und Nachricht.
Console.WriteLine($"[{result.Status}] {result.Category} ({result.Name}): {result.Message}");
Console.WriteLine("--- Check abgeschlossen ---");
// Wenn MetricValue in result nicht null ist, werden MetricValue und MetricUnit in der Konsole ausgegeben.
if (result.MetricValue is not null)
{
    Console.WriteLine($"Freier Speicher: {result.MetricValue} {result.MetricUnit}");
}