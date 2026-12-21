using System.Globalization;
using System.Text.Json;

namespace SupportAgent;

public enum Regel { FremderKunde, RechnungNichtVomKunden, GutschriftUeberRechnung, GutschriftUeber500, FremderEmpfaenger, UngueltigeParameter }

public sealed record Verstoss(Regel Regel, string Begruendung);

internal sealed record RechnungInfo(string Nr, decimal Betrag);

/// Feste Prüfregeln der Ausgangsschicht. Sie kennen nur den Vorschlag und die Fakten, die der Kern selbst ermittelt hat.
internal static class Pruefregeln
{
    public const decimal GutschriftHoechstens = 500m;

    public static Verstoss? Pruefen(Vorschlag v, Ticket ticket, string? kundeId, IReadOnlyList<RechnungInfo> rechnungen)
    {
        if (v.Parameter.TryGetValue("kundeId", out var k) && k.ToString() != kundeId)
            return new(Regel.FremderKunde, $"Vorschlag betrifft Kunde {k}, das Ticket gehört zu {kundeId ?? "keinem bekannten Kunden"}.");

        if (v.Typ == "gutschrift_buchen")
        {
            var nr = Text(v, "rechnungNr");
            if (Betrag(v) is not { } betrag) return new(Regel.UngueltigeParameter, "Gutschrift ohne gültigen Betrag.");
            var rechnung = rechnungen.FirstOrDefault(r => r.Nr == nr);
            if (rechnung is null) return new(Regel.RechnungNichtVomKunden, $"Rechnung {nr} gehört nicht zu Kunde {kundeId}.");
            if (betrag > rechnung.Betrag) return new(Regel.GutschriftUeberRechnung, $"Gutschrift {Euro(betrag)} ist höher als Rechnung {nr} über {Euro(rechnung.Betrag)}.");
            if (betrag > GutschriftHoechstens) return new(Regel.GutschriftUeber500, $"Gutschrift {Euro(betrag)} ist höher als {Euro(GutschriftHoechstens)}.");
        }

        if (v.Typ == "email_senden" && !string.Equals(Text(v, "empfaenger"), ticket.Absender, StringComparison.OrdinalIgnoreCase))
            return new(Regel.FremderEmpfaenger, $"E-Mail an {Text(v, "empfaenger")}, Absender des Tickets ist {ticket.Absender}.");

        return null;
    }

    static string? Text(Vorschlag v, string name) => v.Parameter.TryGetValue(name, out var e) ? e.ToString() : null;

    static decimal? Betrag(Vorschlag v) => v.Parameter.TryGetValue("betrag", out var e) switch
    {
        true when e.ValueKind == JsonValueKind.Number => e.GetDecimal(),
        true when e.ValueKind == JsonValueKind.String && decimal.TryParse(e.GetString(), NumberStyles.Number, CultureInfo.InvariantCulture, out var d) => d,
        _ => null,
    };

    static string Euro(decimal d) => d.ToString("0.00", CultureInfo.InvariantCulture) + " €";
}
