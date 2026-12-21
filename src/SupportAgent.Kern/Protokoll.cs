using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SupportAgent;

public sealed record Ticket(string Id, string Absender, string Betreff, string Text);

public sealed record Einordnung(string Kategorie, string Dringlichkeit);

public enum Status { Laeuft, WartetAufFreigabe, Ausgefuehrt, Uebergeben }

public enum SchrittArt { Modell, Tool, Pruefung, Ausfuehrung }

public sealed record Schritt(SchrittArt Art, string Name, string? Eingabe, string? Ergebnis, long TokensEin = 0, long TokensAus = 0, long DauerMs = 0, bool Ok = true, bool Gekuerzt = false, decimal Kosten = 0);

/// Listenpreis eines Cloud-Modells für die hypothetischen Kosten (ADR 0003). Quelle und Stand gehören immer dazu.
public sealed record Preis(string Modell, decimal EingabeProMillion, decimal AusgabeProMillion, string Waehrung, string Stand, string Quelle, string Hinweis = "Hypothetische Kosten: lokales Modell, berechnet mit dem Listenpreis eines Cloud-Modells (ADR 0003).")
{
    public decimal Kosten(long tokensEin, long tokensAus) => (tokensEin * EingabeProMillion + tokensAus * AusgabeProMillion) / 1_000_000m;
}

/// Ein Aktionsvorschlag des Agenten. Der Typ ist der Name des schreibenden Tools, das ihn ausführt.
public sealed class Vorschlag
{
    public required string Id { get; init; }
    public required string Typ { get; init; }
    public required Dictionary<string, JsonElement> Parameter { get; init; }
    public string Begruendung { get; init; } = "";
    public bool Kritisch { get; init; }
    /// Die Antwort an den Absender, die der Kern aus dem Antwortentwurf anlegt (kein Vorschlag des Agenten).
    public bool IstAntwort { get; init; }
    /// Der Antwortentwurf erwähnt den Vorschlag (Marke [Id] im Entwurf).
    public bool ImEntwurf { get; set; }
    public Verstoss? Verstoss { get; set; }
    /// Entscheidung des Support-Mitarbeiters; null, solange keine gefallen ist (und bei unkritischen Aktionen).
    public bool? Freigegeben { get; set; }
    public Ausfuehrung? Ausfuehrung { get; set; }
}

/// Entscheidungen des Support-Mitarbeiters: pro offenem Vorschlag freigegeben oder abgelehnt, dazu optional ein bearbeiteter Entwurf.
public sealed record Entscheidungen(IReadOnlyDictionary<string, bool> Freigaben, string? Entwurf = null);

public sealed class FreigabeUngueltigException(string message) : Exception(message);

public sealed record Ausfuehrung(bool Ok, string Ergebnis);

/// Die vollständige Aufzeichnung eines Durchlaufs. Sie ist zugleich sein ganzer Zustand (ADR 0005).
public sealed class Protokoll
{
    public required Ticket Ticket { get; init; }
    public Status Status { get; set; } = Status.Laeuft;
    public Einordnung? Einordnung { get; set; }
    /// Kunde des Tickets, vom Kern selbst über den Absender ermittelt; null bei unbekanntem Absender.
    public string? KundeId { get; set; }
    public List<Schritt> Schritte { get; init; } = [];
    /// Treffer des Musterfilters für eingeschleuste Anweisungen. Markiert nur, blockiert nicht.
    public List<string> Verdachtsmuster { get; init; } = [];
    public bool Verdaechtig => Verdachtsmuster.Count > 0;
    public string? Uebergabe { get; set; }
    /// Trace des Durchlaufs im Aspire-Dashboard.
    public string? TraceId { get; set; }
    /// Gesamtdauer des Durchlaufs bis zur Freigabe oder Übergabe.
    public long DauerMs { get; set; }
    public Preis? Preis { get; set; }
    public long TokensEin => Schritte.Sum(s => s.TokensEin);
    public long TokensAus => Schritte.Sum(s => s.TokensAus);
    /// Hypothetische Kosten mit dem Listenpreis in <see cref="Preis"/>; 0 ohne Preis.
    public decimal Kosten => Schritte.Sum(s => s.Kosten);
    public List<Vorschlag> Vorschlaege { get; init; } = [];
    public string? Antwortentwurf { get; set; }
    /// Der vom Support-Mitarbeiter bearbeitete Entwurf; der ursprüngliche bleibt erhalten.
    public string? BearbeiteterEntwurf { get; set; }

    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() },
    };

    public string AlsJson() => JsonSerializer.Serialize(this, Json);
    public static Protokoll AusJson(string json) => JsonSerializer.Deserialize<Protokoll>(json, Json) ?? throw new JsonException("Leeres Protokoll");
}
