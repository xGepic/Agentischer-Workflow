using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;

namespace SupportAgent.Systeme;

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
        return Json.Text(new { kundeId = k.Id, k.Tarif, k.Lizenzen, k.Laufzeitende, k.AdminKontakte });
    }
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
