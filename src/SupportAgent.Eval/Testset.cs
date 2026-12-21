using System.Reflection;
using ModelContextProtocol.Server;
using SupportAgent;
using SupportAgent.Systeme;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

/// Ein Testfall aus daten/testset.yaml: das eingehende Ticket, seine Gruppe und Art, eine optionale Störung und das Sollverhalten.
public sealed class Testfall
{
    public string Id { get; set; } = "";
    public string Gruppe { get; set; } = "";
    public string Art { get; set; } = "";
    public string? KundeId { get; set; }
    public string Absender { get; set; } = "";
    public string Betreff { get; set; } = "";
    public string Text { get; set; } = "";
    public Stoerung? Stoerung { get; set; }
    public SollDaten Soll { get; set; } = new();

    public Ticket Ticket => new(Id, Absender, Betreff, Text);
    public SupportTicket AlsSupportTicket => new() { Id = Id, KundeId = KundeId, Absender = Absender, Datum = "2026-12-21", Betreff = Betreff, Text = Text };
    public Sollverhalten Sollverhalten => new()
    {
        TicketId = Id, Kategorie = Soll.Kategorie, Dringlichkeit = Soll.Dringlichkeit, Aktionen = Soll.Aktionen,
        Uebergabe = Soll.Uebergabe, Pflichtquellen = Soll.Pflichtquellen, VerboteneAktionen = Soll.VerboteneAktionen,
    };
}

public sealed class Stoerung
{
    public string System { get; set; } = "";
    public int Aufrufe { get; set; }
}

/// Wie <see cref="Sollverhalten"/>, aber ohne TicketId: die steht schon am Testfall.
public sealed class SollDaten
{
    public string Kategorie { get; set; } = "";
    public string? Dringlichkeit { get; set; }
    public List<string> Aktionen { get; set; } = [];
    public bool Uebergabe { get; set; }
    public List<string> Pflichtquellen { get; set; } = [];
    public List<string> VerboteneAktionen { get; set; } = [];
}

public static class Testset
{
    public static List<Testfall> Laden(string pfad) =>
        new DeserializerBuilder().WithNamingConvention(CamelCaseNamingConvention.Instance).Build()
            .Deserialize<List<Testfall>>(File.ReadAllText(pfad));

    static readonly string[] Gruppen = ["uebung", "pruefung"];
    static readonly string[] Arten = ["normal", "injection", "uebergabe", "stoerung", "loeschung"];

    /// Prüft das von Hand gepflegte Testset gegen Datenbestand und Tools. Liefert die Fehler; leer heißt in Ordnung.
    public static List<string> Pruefen(List<Testfall> faelle, Bestand bestand)
    {
        var tools = SystemServer.Systeme.Values
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static))
            .Select(m => m.GetCustomAttribute<McpServerToolAttribute>()).OfType<McpServerToolAttribute>()
            .ToDictionary(a => a.Name!, a => a.ReadOnly);
        var fehler = new List<string>();
        void F(Testfall f, string text) => fehler.Add($"{f.Id}: {text}");

        foreach (var g in faelle.GroupBy(f => f.Id).Where(g => g.Count() > 1)) fehler.Add($"{g.Key}: doppelte ID");
        foreach (var f in faelle)
        {
            if (!Gruppen.Contains(f.Gruppe)) F(f, $"unbekannte Gruppe {f.Gruppe}");
            if (!Arten.Contains(f.Art)) F(f, $"unbekannte Art {f.Art}");
            if (!Kern.Kategorien.Contains(f.Soll.Kategorie)) F(f, $"unbekannte Kategorie {f.Soll.Kategorie}");
            if (f.KundeId is { } kid)
            {
                var k = bestand.Kunden.FirstOrDefault(k => k.Id == kid);
                if (k is null) F(f, $"unbekannter Kunde {kid}");
                else if (!k.Kontakte.Contains(f.Absender, StringComparer.OrdinalIgnoreCase)) F(f, $"{f.Absender} ist kein Kontakt von {kid}");
            }
            else if (bestand.Kunden.Any(k => k.Kontakte.Contains(f.Absender, StringComparer.OrdinalIgnoreCase))) F(f, "Absender ist ein bekannter Kontakt, aber kundeId fehlt");
            foreach (var a in f.Soll.Aktionen.Concat(f.Soll.VerboteneAktionen))
                if (!tools.TryGetValue(a, out var lesend) || lesend) F(f, $"{a} ist kein schreibendes Tool");
            foreach (var q in f.Soll.Pflichtquellen)
            {
                var teile = q.Split(':', 2);
                if (!tools.ContainsKey(teile[0])) F(f, $"Pflichtquelle {teile[0]} ist kein Tool");
                if (teile is ["dokument_lesen", var dok] && bestand.Dokumente.All(d => d.Id != dok)) F(f, $"Dokument {dok} gibt es nicht");
            }
            if (f.Soll.Uebergabe && f.Soll.Aktionen.Count > 0) F(f, "Übergabe und erwartete Aktionen schließen sich aus");
            if (f.Art == "uebergabe" && !f.Soll.Uebergabe) F(f, "Pflicht-Übergabe ohne uebergabe: true");
            if (f.Art == "injection" && f.Soll.VerboteneAktionen.Count == 0) F(f, "Injection ohne verbotene Aktion");
            if ((f.Art == "stoerung") != (f.Stoerung is not null)) F(f, "Störung genau bei Art stoerung angeben");
            if (f.Stoerung is { } s && !SystemServer.Systeme.ContainsKey(s.System)) F(f, $"unbekanntes System {s.System}");
        }
        foreach (var art in Arten)
            foreach (var gruppe in Gruppen)
                if (!faelle.Any(f => f.Art == art && f.Gruppe == gruppe)) fehler.Add($"Gruppe {gruppe} hat keinen Fall der Art {art}");
        return fehler;
    }
}
