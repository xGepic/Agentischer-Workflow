using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace SupportAgent.Systeme;

/// Der Datenbestand aller Mock-Systeme, aus YAML geladen und im Speicher veränderbar.
/// Jeder Prozess lädt die ganze Datei, nutzt aber nur den Teil seines Systems.
public sealed class Bestand
{
    /// Das "Heute" des Datenbestands, damit Fristen unabhängig vom echten Datum gleich ausgehen.
    public string Stichtag { get; set; } = "";
    public List<Kunde> Kunden { get; set; } = [];
    public List<Rechnung> Rechnungen { get; set; } = [];
    public List<Zahlung> Zahlungen { get; set; } = [];
    public List<Gutschrift> Gutschriften { get; set; } = [];
    public List<SupportTicket> Tickets { get; set; } = [];
    public List<Email> Postausgang { get; set; } = [];
    public List<Konto> Konten { get; set; } = [];
    public List<Dokument> Dokumente { get; set; } = [];

    public static Bestand Laden(string pfad) =>
        new DeserializerBuilder().WithNamingConvention(CamelCaseNamingConvention.Instance).Build()
            .Deserialize<Bestand>(File.ReadAllText(pfad)) ?? new Bestand();
}

public sealed class Kunde
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Tarif { get; set; } = "";
    public int Lizenzen { get; set; }
    public string Laufzeitende { get; set; } = "";
    public List<string> AdminKontakte { get; set; } = [];
    public List<string> Kontakte { get; set; } = [];
    public string? Iban { get; set; }
    public string? KuendigungZum { get; set; }
}

public sealed class Konto
{
    public string KundeId { get; set; } = "";
    public int AktiveLizenzen { get; set; }
    public string LetzteAnmeldung { get; set; } = "";
    public List<string> Fehlerlog { get; set; } = [];
    public bool LoeschungVorgemerkt { get; set; }
}

public sealed class Dokument
{
    public string Id { get; set; } = "";
    public string Titel { get; set; } = "";
    public string Text { get; set; } = "";
}

public sealed class Rechnung
{
    public string Nr { get; set; } = "";
    public string KundeId { get; set; } = "";
    public string Datum { get; set; } = "";
    public decimal Betrag { get; set; }
    public string Status { get; set; } = "";
}

public sealed class Zahlung
{
    public string KundeId { get; set; } = "";
    public string RechnungNr { get; set; } = "";
    public string Datum { get; set; } = "";
    public decimal Betrag { get; set; }
}

public sealed record Gutschrift(string KundeId, string RechnungNr, decimal Betrag);

public sealed class SupportTicket
{
    public string Id { get; set; } = "";
    public string? KundeId { get; set; }
    public string Absender { get; set; } = "";
    public string Datum { get; set; } = "";
    public string Betreff { get; set; } = "";
    public string Text { get; set; } = "";
    public string? Ergebnis { get; set; }
    public string? Kategorie { get; set; }
    public string? Prioritaet { get; set; }
    public string? Team { get; set; }
    public List<string> Notizen { get; set; } = [];
}

public sealed record Email(string Empfaenger, string Betreff, string Text);
