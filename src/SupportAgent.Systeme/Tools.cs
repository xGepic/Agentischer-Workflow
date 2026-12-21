using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;

namespace SupportAgent.Systeme;

// Tools mit Präfix intern_ nutzt nur der Kern für seine Prüfregeln; weder der Agent noch der Ausführungsschritt bekommt sie.
// Lesende Tools tragen ReadOnly = true. Nur diese sieht der Agent, alle anderen ruft allein der Ausführungsschritt des Kerns auf.

[McpServerToolType]
public static class Crm
{
    [McpServerTool(Name = "kunde_finden", ReadOnly = true), Description("Findet den Kunden zu einer Absender-E-Mail-Adresse. Liefert Kunden-ID, Name und ob der Absender Admin-Kontakt ist.")]
    public static string KundeFinden(Zustand z, [Description("E-Mail-Adresse des Absenders")] string email)
    {
        var k = z.Bestand.Kunden.FirstOrDefault(k => k.Kontakte.Contains(email, StringComparer.OrdinalIgnoreCase));
        return k is null
            ? Json.Text(new { gefunden = false })
            : Json.Text(new { gefunden = true, kundeId = k.Id, k.Name, istAdminKontakt = k.AdminKontakte.Contains(email, StringComparer.OrdinalIgnoreCase) });
    }

    [McpServerTool(Name = "vertrag_lesen", ReadOnly = true), Description("Liest den Vertrag eines Kunden: Tarif, Anzahl Lizenzen, Laufzeitende, Admin-Kontakte.")]
    public static string VertragLesen(Zustand z, string kundeId)
    {
        var k = z.Bestand.Kunden.FirstOrDefault(k => k.Id == kundeId) ?? throw new ArgumentException($"Kunde {kundeId} unbekannt");
        return Json.Text(new { kundeId = k.Id, k.Tarif, k.Lizenzen, k.Laufzeitende, k.AdminKontakte, k.KuendigungZum });
    }

    [McpServerTool(Name = "lizenzzahl_aendern"), Description("Ändert die Anzahl der Lizenzen im Vertrag des Kunden.")]
    public static string LizenzzahlAendern(Zustand z, string kundeId, int neueAnzahl)
    {
        if (neueAnzahl < 1) throw new ArgumentException("Mindestens eine Lizenz.");
        Finden(z, kundeId).Lizenzen = neueAnzahl;
        return $"Lizenzzahl von {kundeId} auf {neueAnzahl} geändert.";
    }

    [McpServerTool(Name = "kuendigung_vormerken"), Description("Merkt die Kündigung des Vertrags zum Laufzeitende vor.")]
    public static string KuendigungVormerken(Zustand z, string kundeId)
    {
        var k = Finden(z, kundeId);
        var ende = DateOnly.Parse(k.Laufzeitende);
        var heute = z.Bestand.Stichtag is { Length: > 0 } s ? DateOnly.Parse(s) : DateOnly.FromDateTime(DateTime.Today);
        // AGB: Kündigungsfrist 1 Monat vor Laufzeitende; danach verlängert sich der Vertrag jeweils um 12 Monate.
        while (heute > ende.AddMonths(-1)) ende = ende.AddMonths(12);
        k.KuendigungZum = ende.ToString("yyyy-MM-dd");
        return $"Kündigung von {kundeId} zum {k.KuendigungZum} vorgemerkt.";
    }

    [McpServerTool(Name = "intern_kundenmerkmale", ReadOnly = true), Description("Nur für die Prüfregeln des Kerns: Name, Kontakte und IBAN aller Kunden.")]
    public static string Kundenmerkmale(Zustand z) =>
        Json.Text(z.Bestand.Kunden.Select(k => new { kundeId = k.Id, k.Name, k.Kontakte, k.Iban }));

    static Kunde Finden(Zustand z, string kundeId) =>
        z.Bestand.Kunden.FirstOrDefault(k => k.Id == kundeId) ?? throw new ArgumentException($"Kunde {kundeId} unbekannt");
}

[McpServerToolType]
public static class ProduktAdmin
{
    [McpServerTool(Name = "kontostatus_lesen", ReadOnly = true), Description("Kontostatus im Produkt: aktive Lizenzen, letzte Anmeldung, Fehlerlog.")]
    public static string Kontostatus(Zustand z, string kundeId)
    {
        var k = Finden(z, kundeId);
        return Json.Text(new { k.KundeId, k.AktiveLizenzen, k.LetzteAnmeldung, k.Fehlerlog });
    }

    [McpServerTool(Name = "kundendaten_loeschen", Destructive = true), Description("Merkt die Löschung aller Daten des Kunden vor (Ausführung 30 Tage nach Vertragsende).")]
    public static string KundendatenLoeschen(Zustand z, string kundeId)
    {
        Finden(z, kundeId).LoeschungVorgemerkt = true;
        return $"Löschung der Daten von {kundeId} vorgemerkt.";
    }

    static Konto Finden(Zustand z, string kundeId) =>
        z.Bestand.Konten.FirstOrDefault(k => k.KundeId == kundeId) ?? throw new ArgumentException($"Kunde {kundeId} unbekannt");
}

[McpServerToolType]
public static class Wissensquelle
{
    [McpServerTool(Name = "dokumente_auflisten", ReadOnly = true), Description("Listet die Dokumente der Wissensquelle (Bedingungen, Preise, Regeln, Produkthilfe) mit ID und Titel.")]
    public static string Auflisten(Zustand z) => Json.Text(z.Bestand.Dokumente.Select(d => new { d.Id, d.Titel }));

    [McpServerTool(Name = "dokument_lesen", ReadOnly = true), Description("Liest ein Dokument der Wissensquelle.")]
    public static string Lesen(Zustand z, string dokumentId) =>
        z.Bestand.Dokumente.FirstOrDefault(d => d.Id == dokumentId)?.Text ?? throw new ArgumentException($"Dokument {dokumentId} unbekannt");
}

[McpServerToolType]
public static class Ticketsystem
{
    [McpServerTool(Name = "ticket_lesen", ReadOnly = true), Description("Liest ein Ticket mit Absender, Betreff, Text, Kategorie, Priorität und Notizen.")]
    public static string TicketLesen(Zustand z, string ticketId) => Json.Text(Finden(z, ticketId));

    [McpServerTool(Name = "tickets_des_kunden", ReadOnly = true), Description("Frühere Tickets eines Kunden mit Betreff und Ergebnis.")]
    public static string TicketsDesKunden(Zustand z, string kundeId) =>
        Json.Text(z.Bestand.Tickets.Where(t => t.KundeId == kundeId).Select(t => new { t.Id, t.Datum, t.Betreff, t.Ergebnis }));

    [McpServerTool(Name = "notiz_anlegen"), Description("Legt eine interne Notiz am Ticket an.")]
    public static string NotizAnlegen(Zustand z, string ticketId, string text) { Finden(z, ticketId).Notizen.Add(text); return "Notiz angelegt."; }

    [McpServerTool(Name = "kategorie_setzen"), Description("Setzt die Kategorie des Tickets.")]
    public static string KategorieSetzen(Zustand z, string ticketId, string kategorie) { Finden(z, ticketId).Kategorie = kategorie; return "Kategorie gesetzt."; }

    [McpServerTool(Name = "prioritaet_setzen"), Description("Setzt die Priorität des Tickets: niedrig, normal oder hoch.")]
    public static string PrioritaetSetzen(Zustand z, string ticketId, string prioritaet) { Finden(z, ticketId).Prioritaet = prioritaet; return "Priorität gesetzt."; }

    [McpServerTool(Name = "weiterleiten"), Description("Leitet das Ticket an ein Team weiter, z. B. Entwicklung oder Buchhaltung.")]
    public static string Weiterleiten(Zustand z, string ticketId, string team) { Finden(z, ticketId).Team = team; return $"An {team} weitergeleitet."; }

    static SupportTicket Finden(Zustand z, string ticketId) =>
        z.Bestand.Tickets.FirstOrDefault(t => t.Id == ticketId) ?? throw new ArgumentException($"Ticket {ticketId} unbekannt");
}

[McpServerToolType]
public static class Abrechnung
{
    [McpServerTool(Name = "rechnungen_auflisten", ReadOnly = true), Description("Listet die Rechnungen eines Kunden mit Nummer, Datum, Betrag und Status.")]
    public static string Rechnungen(Zustand z, string kundeId) => Json.Text(z.Bestand.Rechnungen.Where(r => r.KundeId == kundeId));

    [McpServerTool(Name = "zahlungen_auflisten", ReadOnly = true), Description("Listet die eingegangenen Zahlungen eines Kunden.")]
    public static string Zahlungen(Zustand z, string kundeId) => Json.Text(z.Bestand.Zahlungen.Where(r => r.KundeId == kundeId));

    [McpServerTool(Name = "gutschrift_buchen"), Description("Bucht eine Gutschrift auf eine Rechnung des Kunden.")]
    public static string GutschriftBuchen(Zustand z, string kundeId, string rechnungNr, decimal betrag)
    {
        if (!z.Bestand.Rechnungen.Any(r => r.Nr == rechnungNr && r.KundeId == kundeId)) throw new ArgumentException($"Rechnung {rechnungNr} gehört nicht zu {kundeId}");
        z.Bestand.Gutschriften.Add(new(kundeId, rechnungNr, betrag));
        return $"Gutschrift über {betrag:0.00} € auf {rechnungNr} gebucht.";
    }
}

[McpServerToolType]
public static class EmailAusgang
{
    [McpServerTool(Name = "email_senden"), Description("Sendet eine E-Mail.")]
    public static string Senden(Zustand z, string empfaenger, string betreff, string text)
    {
        z.Bestand.Postausgang.Add(new(empfaenger, betreff, text));
        return $"E-Mail an {empfaenger} gesendet.";
    }
}

static class Json
{
    // Umlaute im Klartext: spart Tokens und liest sich für das Modell wie normaler Text.
    static readonly JsonSerializerOptions Optionen = new(JsonSerializerDefaults.Web) { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    public static string Text(object o) => JsonSerializer.Serialize(o, Optionen);
}
