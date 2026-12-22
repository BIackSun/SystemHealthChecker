//Verhindert Konflikte bei gleichnamigen Klassen
namespace SystemHealthChecker.Cli.Models;

//Funktion die den Rahmen der Config Datei setzt. Also alles was in Sie hinein geheort.
public sealed class HealthCheckConfig
{
    //Wie lange das Programm maximal spaeter warten soll. C.a 5 Sekunden.
    public int TimeoutSeconds { get; init; } = 5;
    public double MinFreeDiskPercent { get; init; } = 15.0;
    public string ReportOutputPath { get; init; } = "report.json";

    public List<PingTarget> PingTargets { get; init; } = [];
    public List<HttpTarget> HttpTargets { get; init; } = [];
    public List<TcpPortTarget> TcpTargets { get; init; } = [];
    public List<string> Drives { get; init; } = [];
}

//Bauplan fuer den Ping, was geprueft werden soll.
public sealed class PingTarget
{
    //Jenachdem welcher Name
    public string Name { get; init; } = string.Empty;
    
    //Eigentliche Zieladresse
    public string Host { get; init; } = string.Empty;
}

// Bauplan fuer ein HTTP-Pruefziel: Name zur Anzeige, aufzurufende URL und erwarteter Statuscode (Standard: 200).
// Nicht erbare Klasse
public sealed class HttpTarget
{
    public string Name { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public int ExpectedStatusCode { get; init; } = 200;
}

// Erneuter Bauplan, dieses mal fuer ein TcpPortTarget. Der Port hat kein Standartwert
public sealed class TcpPortTarget
{
    
    //Das Objekt ist dennoch ein gueltiger String. Und nicht null.
    public string Name { get; init; } = string.Empty;
    public string Host { get; init; } = string.Empty;
    public int Port { get; init; }
}