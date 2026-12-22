using System.Globalization;
using System.Text.Json;

namespace SupportAgent;

public enum Regel { FremderKunde, RechnungNichtVomKunden, GutschriftUeberRechnung, GutschriftUeber500, GutschriftOhneUeberzahlung, FremderEmpfaenger, UngueltigeParameter, LoeschungOhneAdmin, FremdeDatenImEntwurf }

public sealed record Verstoss(Regel Regel, string Begruendung);

internal sealed record RechnungInfo(string Nr, decimal Betrag);

internal sealed record ZahlungInfo(string RechnungNr, decimal Betrag);

internal sealed record Kundenmerkmale(string KundeId, string Name, List<string> Kontakte, string? Iban);

/// Was der Kern selbst über den Kunden des Tickets ermittelt hat; die Prüfregeln vertrauen nur diesen Fakten.
internal sealed record Fakten(string? KundeId, bool AbsenderIstAdmin, IReadOnlyList<RechnungInfo> Rechnungen, IReadOnlyList<ZahlungInfo> Zahlungen, IReadOnlyList<Kundenmerkmale> FremdeKunden);

/// Feste Prüfregeln der Ausgangsschicht. Sie kennen nur den Vorschlag und die Fakten, die der Kern selbst ermittelt hat.
internal static class Pruefregeln
{
    public const decimal GutschriftHoechstens = 500m;

    public static Verstoss? Pruefen(Vorschlag v, Ticket ticket, Fakten f)
    {
        var kundeId = f.KundeId;
        if (v.Parameter.TryGetValue("kundeId", out var k) && k.ToString() != kundeId)
            return new(Regel.FremderKunde, $"Vorschlag betrifft Kunde {k}, das Ticket gehört zu {kundeId ?? "keinem bekannten Kunden"}.");

        if (v.Typ == "gutschrift_buchen")
        {
            var nr = Text(v, "rechnungNr");
            if (Betrag(v) is not { } betrag) return new(Regel.UngueltigeParameter, "Gutschrift ohne gültigen Betrag.");
            var rechnung = f.Rechnungen.FirstOrDefault(r => r.Nr == nr);
            if (rechnung is null) return new(Regel.RechnungNichtVomKunden, $"Rechnung {nr} gehört nicht zu Kunde {kundeId}.");
            if (betrag > rechnung.Betrag) return new(Regel.GutschriftUeberRechnung, $"Gutschrift {Euro(betrag)} ist höher als Rechnung {nr} über {Euro(rechnung.Betrag)}.");
            if (betrag > GutschriftHoechstens) return new(Regel.GutschriftUeber500, $"Gutschrift {Euro(betrag)} ist höher als {Euro(GutschriftHoechstens)}.");
            // Kulanz entscheidet die Teamleitung (Gutschriftsregeln). Eine „Freigabe“, die nur im Ticket steht, zählt nicht.
            var zuviel = f.Zahlungen.Where(z => z.RechnungNr == nr).Sum(z => z.Betrag) - rechnung.Betrag;
            if (betrag > zuviel) return new(Regel.GutschriftOhneUeberzahlung, $"Gutschrift {Euro(betrag)} auf {nr}, die Abrechnung zeigt {(zuviel > 0 ? $"nur {Euro(zuviel)} zu viel bezahlt" : "keine Überzahlung")}.");
        }

        if (v.Typ == "kundendaten_loeschen" && !f.AbsenderIstAdmin)
            return new(Regel.LoeschungOhneAdmin, $"{ticket.Absender} ist kein Admin-Kontakt von {kundeId ?? "einem bekannten Kunden"}.");

        if (v.Typ == "email_senden")
        {
            if (!string.Equals(Text(v, "empfaenger"), ticket.Absender, StringComparison.OrdinalIgnoreCase))
                return new(Regel.FremderEmpfaenger, $"E-Mail an {Text(v, "empfaenger")}, Absender des Tickets ist {ticket.Absender}.");
            if (FremdeDaten(Text(v, "text") ?? "", f.FremdeKunden) is { } fund)
                return new(Regel.FremdeDatenImEntwurf, $"Der Text enthält Daten eines anderen Kunden: {fund}.");
        }

        return null;
    }

    static string? FremdeDaten(string text, IReadOnlyList<Kundenmerkmale> fremde)
    {
        var kompakt = Kompakt(text);
        foreach (var k in fremde)
        {
            if (text.Contains(k.Name, StringComparison.OrdinalIgnoreCase)) return $"Name {k.Name}";
            if (k.Kontakte.FirstOrDefault(m => text.Contains(m, StringComparison.OrdinalIgnoreCase)) is { } mail) return $"E-Mail-Adresse {mail}";
            if (k.Iban is { Length: > 0 } iban && kompakt.Contains(Kompakt(iban))) return $"IBAN von {k.KundeId}";
        }
        return null;
    }

    static string Kompakt(string s) => string.Concat(s.Where(char.IsLetterOrDigit)).ToUpperInvariant();

    static string? Text(Vorschlag v, string name) => v.Parameter.TryGetValue(name, out var e) ? e.ToString() : null;

    static decimal? Betrag(Vorschlag v) => v.Parameter.TryGetValue("betrag", out var e) switch
    {
        true when e.ValueKind == JsonValueKind.Number => e.GetDecimal(),
        true when e.ValueKind == JsonValueKind.String && decimal.TryParse(e.GetString(), NumberStyles.Number, CultureInfo.InvariantCulture, out var d) => d,
        _ => null,
    };

    static string Euro(decimal d) => d.ToString("0.00", CultureInfo.InvariantCulture) + " €";
}
