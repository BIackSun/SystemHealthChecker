namespace SystemHealthChecker.Cli.Models;

// Auswahl setzen erlaubter fester zustaende
public enum CheckStatus
{
    Ok,
    Warn,
    Fail
}

// Bauplan fuer die Daten eines einzelnen Check-Ergebnisses, die nach einem Check gespeichert werden.
public sealed class CheckResultItem
{
    public string Category { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public CheckStatus Status { get; init; }
    public double? MetricValue { get; init; }
    public string MetricUnit { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
}

// Bauplan fuer den Gesamtbericht eines Durchlaufs: Zeitpunkt, Hostname, Gesamtzustand und alle einzelnen Check-Ergebnisse.
public sealed class HealthReport
{
    public DateTimeOffset GeneratedAtUtc { get; init; }
    public string MachineName { get; init; } = string.Empty;
    public CheckStatus OverallStatus { get; init; }
    public List<CheckResultItem> Items { get; init; } = [];
}