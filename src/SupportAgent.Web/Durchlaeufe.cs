using System.Threading.Channels;
using ModelContextProtocol.Client;

namespace SupportAgent.Web;

/// Die Protokolle der Web-App, eine JSON-Datei pro Ticket. Sie sind der ganze Zustand (ADR 0005).
public sealed class Ablage
{
    readonly string ordner;

    public Ablage(string ordner)
    {
        this.ordner = ordner;
        Directory.CreateDirectory(ordner);
        // Ein Neustart unterbricht laufende Durchläufe; sie gehen an einen Menschen.
        foreach (var p in Alle().Where(p => p.Status == Status.Laeuft))
        {
            p.Status = Status.Uebergeben;
            p.Uebergabe = "Der Durchlauf wurde durch einen Neustart der Web-App unterbrochen.";
            Speichern(p);
        }
    }

    /// Zuletzt geänderte zuerst.
    public List<Protokoll> Alle() => [.. MitZeit().Select(x => x.Protokoll)];

    /// Mit dem Zeitpunkt der letzten Änderung (für "heute ausgeführt"), zuletzt geänderte zuerst.
    public List<(Protokoll Protokoll, DateTime Geaendert)> MitZeit() =>
        [.. Directory.EnumerateFiles(ordner, "*.json").Select(d => (Protokoll.AusJson(File.ReadAllText(d)), File.GetLastWriteTime(d))).OrderByDescending(x => x.Item2)];

    public Protokoll? Laden(string ticketId)
    {
        var datei = Datei(ticketId);
        return File.Exists(datei) ? Protokoll.AusJson(File.ReadAllText(datei)) : null;
    }

    /// Schreibt erst in eine Hilfsdatei und ersetzt dann, damit nie ein halbes Protokoll gelesen wird.
    public void Speichern(Protokoll p)
    {
        var datei = Datei(p.Ticket.Id);
        File.WriteAllText(datei + ".tmp", p.AlsJson());
        File.Move(datei + ".tmp", datei, overwrite: true);
    }

    readonly SemaphoreSlim freigabeSperre = new(1, 1);

    /// Wendet eine Freigabe an und speichert. Nacheinander und mit frisch geladenem Protokoll, damit ein doppelt
    /// abgeschicktes Formular den Status "ausgeführt" sieht und nichts zweimal ausführt.
    public async Task FreigebenAsync(string ticketId, Func<Protokoll, Task<Protokoll>> freigabe)
    {
        await freigabeSperre.WaitAsync();
        try
        {
            var p = Laden(ticketId) ?? throw new FreigabeUngueltigException($"Ticket {ticketId} gibt es nicht.");
            try { Speichern(await freigabe(p)); }
            catch (Exception ex) when (ex is not FreigabeUngueltigException)
            {
                // Ein Teil der Aktionen kann schon gelaufen sein: festhalten und an einen Menschen geben, nie erneut ausführen.
                p.Status = Status.Uebergeben;
                p.Uebergabe = $"Freigabe abgebrochen: {ex.Message}";
                Speichern(p);
                throw;
            }
        }
        finally { freigabeSperre.Release(); }
    }

    string Datei(string ticketId) =>
        Path.Combine(ordner, Path.GetFileName(ticketId) + ".json"); // GetFileName: keine Pfade aus der URL
}

/// Verbindet Modell und Systeme beim ersten Durchlauf und hält den Kern.
public sealed class Agent
{
    public Dictionary<string, Uri> Adressen { get; } = Anbindung.Systemadressen();
    readonly Lock sperre = new();
    Task<Kern>? kern;

    /// Verbindet beim ersten Aufruf; schlägt das fehl, versucht es der nächste Aufruf erneut.
    public Task<Kern> KernAsync()
    {
        lock (sperre) return kern is { IsFaulted: false, IsCanceled: false } ? kern : kern = VerbindenAsync();
    }

    async Task<Kern> VerbindenAsync()
    {
        List<McpClient> systeme = [.. await Task.WhenAll(Adressen.Select(a => Anbindung.VerbindenAsync(a.Key, a.Value)))];
        return new Kern(Anbindung.Modell(), systeme, preis: Anbindung.Preis());
    }
}

/// Hintergrunddienst: eingehende Tickets laufen nacheinander durch den Kern, die Oberfläche wartet nicht darauf.
public sealed class Durchlaeufe(Ablage ablage, Agent agent, ILogger<Durchlaeufe> log) : BackgroundService
{
    readonly Channel<Ticket> warteschlange = Channel.CreateUnbounded<Ticket>();

    public void Einreihen(Ticket ticket)
    {
        ablage.Speichern(new Protokoll { Ticket = ticket });
        warteschlange.Writer.TryWrite(ticket);
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        await foreach (var ticket in warteschlange.Reader.ReadAllAsync(ct))
        {
            try
            {
                var kern = await agent.KernAsync();
                ablage.Speichern(await kern.DurchlaufStartenAsync(ticket, ct));
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                log.LogError(ex, "Durchlauf {Ticket} abgebrochen", ticket.Id);
                ablage.Speichern(new Protokoll { Ticket = ticket, Status = Status.Uebergeben, Uebergabe = $"Durchlauf abgebrochen: {ex.Message}" });
            }
        }
    }
}
