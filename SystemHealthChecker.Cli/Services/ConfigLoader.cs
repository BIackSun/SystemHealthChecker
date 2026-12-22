using System.Text.Json;
using SystemHealthChecker.Cli.Models;

namespace SystemHealthChecker.Cli.Services;

// Static gehoert zur Klasse selbst, es ist somit kein new noetig. 
public static class ConfigLoader
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    // Eine reihe von bedingungen werden hier geprueft
    public static HealthCheckConfig Load(string path)
    {
        //Ueberpruefen ob die Datei ueberhaupt existiert, falls nicht kommt ein fehler
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Konfigurationsdatei nicht gefunden: {path}", path);
        }

        string json = File.ReadAllText(path);
        //Ueberpruefen JSON-Text wird in ein C#-Objekt umgewandelt.
        HealthCheckConfig? config = JsonSerializer.Deserialize<HealthCheckConfig>(json, SerializerOptions);
        if (config is null)
        {
            throw new InvalidOperationException("Konfiguration konnte nicht gelesen werden.");
        }
        //Ueberpruefen ob die wartezeit richtig eingetragen wurde
        if (config.TimeoutSeconds <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(config.TimeoutSeconds), "TimeoutSeconds muss groesser als 0 sein.");
        }
        //Pruefen, ob der Mindestwert fuer freien Speicher zwischen 0 und 100 Prozent liegt
        if (config.MinFreeDiskPercent is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(config.MinFreeDiskPercent), "MinFreeDiskPercent muss zwischen 0 und 100 liegen.");
        }
        //Pruefen ob ueberhaupt ein Pruefziel eingetragen wurde
        bool hasAnyTarget =
            config.PingTargets.Count > 0 ||
            config.HttpTargets.Count > 0 ||
            config.TcpTargets.Count > 0;

        //Falls kein Pruefziel vorhanden sein sollte
        if (!hasAnyTarget)
        {
            throw new InvalidOperationException("Es ist mindestens ein Pruefziel (Ping, HTTP oder TCP) erforderlich.");
        }

        return config;
    }
}