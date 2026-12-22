using SystemHealthChecker.Cli.Models;

namespace SystemHealthChecker.Cli.Checks;

public static class DiskCheck
{
    //Startet die eigentliche festplatten Pruefung in einer Methode. 
    public static CheckResultItem Run(string driveName, double minFreeDiskPercent)
    {
        // Erzeugt ein DriveInfo-Objekt fuer das angegebene Laufwerk.
        DriveInfo drive = new(driveName);

        //Prueft, ob das Laufwerk nicht bereit ist.
        if (!drive.IsReady)
        {
            //Standardisierte Rueckgabe eines Pruefergebnisses sollte ein Laufwerk nicht vorhanden sein.
            return new CheckResultItem
            {
                Category = "Disk",
                Name = driveName,
                Status = CheckStatus.Fail,
                MetricValue = null,
                MetricUnit = "%",
                Message = "Laufwerk nicht bereit oder nicht gefunden."
            };
        }
        // Berechnet den verfuegbaren freien Speicher in Prozent (wandelt dafuer zuerst in double um).
        double freePercent = (double)drive.AvailableFreeSpace / drive.TotalSize * 100.0;
        double roundedPercent = Math.Round(freePercent, 1);

        //Prueft, ob der freie Speicher mindestens dem verlangten Minimum entspricht, und setzt entsprechend Ok oder Warn.
        CheckStatus status = freePercent >= minFreeDiskPercent
            ? CheckStatus.Ok
            : CheckStatus.Warn;
            
        //Speichern des Status in die Variable links. Und abgleichen ob status und CheckStatus gleich sind.
        string message = status == CheckStatus.Ok
            ? $"Freier Speicher im Soll (Mindestwert: {minFreeDiskPercent} %)."
            : $"Freier Speicher unter Mindestwert ({minFreeDiskPercent} %).";

        // Gibt das fertige Pruefergebnis mit Prozentwert, Status und Meldung zurueck.
        return new CheckResultItem
        {
            Category = "Disk",
            Name = driveName,
            Status = status,
            MetricValue = roundedPercent,
            MetricUnit = "%",
            Message = message
        };
    }
}