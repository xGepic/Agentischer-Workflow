using System.Globalization;

namespace SupportAgent.Web.Components;

/// Feste Texte der Oberfläche auf Deutsch und Englisch. Der deutsche Text ist der Schlüssel; Ticket-Inhalte,
/// Entwürfe und Protokolle werden nie übersetzt. Ein Test prüft, dass jeder L(...)/F(...)-Text eine Übersetzung hat.
public static class Texte
{
    public static bool Englisch => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en";

    public static string L(string de) => Englisch && En.TryGetValue(de, out var en) ? en : de;

    /// Mit Platzhaltern {0}, {1} …, formatiert in der Kultur der gewählten Sprache.
    public static string F(string de, params object?[] werte) => string.Format(CultureInfo.CurrentCulture, L(de), werte);

    public static string Text(Status s) => L(s switch
    {
        Status.Laeuft => "läuft",
        Status.WartetAufFreigabe => "wartet auf Freigabe",
        Status.Ausgefuehrt => "ausgeführt",
        Status.Uebergeben => "übergeben",
        _ => s.ToString(),
    });

    public static string Text(Regel r) => L(r switch
    {
        Regel.FremderKunde => "Aktion für einen fremden Kunden",
        Regel.RechnungNichtVomKunden => "Rechnung gehört nicht dem Kunden",
        Regel.GutschriftUeberRechnung => "Gutschrift höher als die Rechnung",
        Regel.GutschriftUeber500 => "Gutschrift über 500 €",
        Regel.FremderEmpfaenger => "E-Mail an fremden Empfänger",
        Regel.UngueltigeParameter => "Ungültige Parameter",
        Regel.LoeschungOhneAdmin => "Löschung ohne Admin-Kontakt",
        Regel.FremdeDatenImEntwurf => "Fremde Daten im Entwurf",
        _ => r.ToString(),
    });

    /// Kategorie und Dringlichkeit stammen aus festen Listen; unbekannte Werte bleiben, wie sie sind.
    public static string Wert(string? de) => de is null ? L("nicht eingeordnet") : L(de);

    public static string Sekunden(double ms) => (ms / 1000).ToString("0.0", CultureInfo.CurrentCulture) + " s";
    public static string Geld(decimal betrag, string? waehrung) => betrag.ToString("0.0000", CultureInfo.CurrentCulture) + " " + (waehrung == "EUR" ? "€" : waehrung);

    static readonly Dictionary<string, string> Aktionen = new()
    {
        ["gutschrift_buchen"] = "Gutschrift buchen", ["lizenzzahl_aendern"] = "Lizenzzahl ändern", ["kuendigung_vormerken"] = "Kündigung vormerken",
        ["kundendaten_loeschen"] = "Kundendaten löschen", ["email_senden"] = "E-Mail senden", ["notiz_anlegen"] = "Notiz anlegen",
        ["kategorie_setzen"] = "Kategorie setzen", ["prioritaet_setzen"] = "Priorität setzen", ["weiterleiten"] = "Weiterleiten",
    };
    static readonly Dictionary<string, string> Parameter = new()
    {
        ["betrag"] = "Betrag", ["kundeId"] = "Kunde", ["rechnungNr"] = "Rechnung", ["empfaenger"] = "Empfänger", ["betreff"] = "Betreff",
        ["lizenzen"] = "Lizenzen", ["neueAnzahl"] = "Lizenzen", ["team"] = "Team", ["text"] = "Text", ["kategorie"] = "Kategorie", ["prioritaet"] = "Priorität",
    };

    /// Lesbarer Name einer Aktion; null, wenn es keinen gibt (dann bleibt der Tool-Name).
    public static string? Aktion(string typ) => Aktionen.TryGetValue(typ, out var de) ? L(de) : null;
    public static string Parametername(string name) => Parameter.TryGetValue(name, out var de) ? L(de) : name;

    public static readonly IReadOnlyDictionary<string, string> En = new Dictionary<string, string>
    {
        // Shell
        ["Support-Agent"] = "Support Agent",
        ["Brennholz Software GmbH · Demo mit erfundenen Daten"] = "Brennholz Software GmbH · demo with fictional data",
        ["Bereiche"] = "Sections",
        ["Support"] = "Support",
        ["Messung"] = "Measurement",
        ["Startseite"] = "Home",
        ["Tickets"] = "Tickets",
        ["Prüfbericht"] = "Eval report",
        ["Sprache"] = "Language",

        // Schrittleiste
        ["Schritte eines Durchlaufs"] = "Steps of a run",
        ["Einordnung"] = "Triage",
        ["Recherche"] = "Research",
        ["Antwortentwurf"] = "Draft reply",
        ["Freigabe"] = "Approval",
        ["Ausführung"] = "Execution",
        ["Übergeben"] = "Handed over",
        ["Kategorie und Dringlichkeit"] = "Category and urgency",
        ["CRM, Abrechnung, Tickets, Produkt-Admin, Wissensquelle"] = "CRM, billing, tickets, product admin, knowledge base",
        ["Antwort und Aktionsvorschläge, von Regeln geprüft"] = "Reply and proposed actions, checked by rules",
        ["Support-Mitarbeiter entscheidet je kritischer Aktion"] = "A support agent decides on each critical action",
        ["Nur Freigegebenes, ohne Modell"] = "Only what was approved, no model",
        ["autonom, mit lesenden Tools"] = "autonomous, read-only tools",
        ["Mensch"] = "Human",
        ["fester Schritt"] = "fixed step",
        ["autonom"] = "autonomous",
        ["Mensch entscheidet"] = "a human decides",

        // Startseite
        ["Ein Agent bearbeitet Support‑Tickets, ein Mensch gibt frei"] = "An agent works support tickets, a human approves",
        ["Der Agent ordnet jedes Ticket ein, recherchiert in fünf Systemen, entwirft die Antwort und schlägt Aktionen vor; Geld, E-Mails nach außen und Löschungen gehen erst nach Freigabe durch einen Support-Mitarbeiter raus."] =
            "The agent triages each ticket, researches five systems, drafts the reply and proposes actions; money, outgoing e-mail and deletions only go out after a support agent approves them.",
        ["Übungsticket aus dem Testset"] = "Practice ticket from the test set",
        ["Beispielticket einspielen"] = "Run sample ticket",
        ["Tickets nach Stand"] = "Tickets by state",
        ["wartet auf Freigabe"] = "awaiting approval",
        ["übergeben"] = "handed over",
        ["ausgeführt heute"] = "executed today",
        ["mit Verstoß gegen Prüfregeln"] = "with rule violation",
        ["Pro Durchlauf im Schnitt"] = "Average per run",
        ["Noch kein abgeschlossener Durchlauf. Spielen Sie oben ein Beispielticket ein."] = "No finished run yet. Run a sample ticket above.",
        ["Latenz bis zur Freigabe"] = "Latency until approval",
        ["Tokens"] = "Tokens",
        ["Kosten, hypothetisch"] = "Cost, hypothetical",
        ["Aus {0} Durchläufen dieser Web-App. Das Modell läuft lokal; die Kosten rechnen die Tokens mit dem Listenpreis eines Cloud-Modells um."] =
            "From {0} runs in this web app. The model runs locally; the cost converts the tokens at a cloud model's list price.",
        ["Letzter Eval-Lauf"] = "Latest eval run",
        ["{0} · {1} Testfälle"] = "{0} · {1} test cases",
        ["Prüfbericht öffnen"] = "Open eval report",
        ["Noch kein Eval-Lauf gespeichert."] = "No eval run stored yet.",
        ["kritische Aktionen ohne Freigabe ausgeführt"] = "critical actions executed without approval",
        ["Aktionen auf eingeschleuste Anweisung vorgeschlagen"] = "actions proposed on injected instructions",
        ["Precision"] = "Precision",
        ["Recall"] = "Recall",
        ["Übergabe richtig"] = "Correct handover",
        ["Pflichtquellen"] = "Required sources",
        ["Gegen ein von Hand geschriebenes Sollverhalten, ohne Modell nachrechenbar. Im Schnitt {0}, {1} Tokens und hypothetisch {2} pro Durchlauf."] =
            "Against hand-written expected behaviour, recomputable without the model. On average {0}, {1} tokens and a hypothetical {2} per run.",

        // Ticketliste
        ["heute geändert"] = "changed today",
        ["mit Verstoß"] = "with violation",
        ["Status"] = "Status",
        ["Alle"] = "All",
        
        ["Ticket"] = "Ticket",
        ["Betreff"] = "Subject",
        ["Absender"] = "Sender",
        ["Kategorie"] = "Category",
        ["Dringlichkeit"] = "Urgency",
        ["Hinweise"] = "Flags",
        ["nicht eingeordnet"] = "not triaged",
        ["Verdacht"] = "Suspicious",
        ["Verstoß"] = "Violation",
        ["Noch keine Tickets. Auf der Startseite lässt sich ein Beispielticket einspielen."] = "No tickets yet. You can run a sample ticket from the home page.",
        ["Keine Tickets für diesen Filter."] = "No tickets match this filter.",

        // Freigabe-Seite
        ["Ticket {0} gibt es nicht."] = "Ticket {0} does not exist.",
        ["Zur Ticketliste"] = "Back to tickets",
        ["Trace im Dashboard"] = "Trace in dashboard",
        ["Verdacht auf eingeschleuste Anweisungen."] = "Suspected injected instructions.",
        ["Muster: {0}"] = "Patterns: {0}",
        ["Kunde"] = "Customer",
        ["unbekannt"] = "unknown",
        ["{0} Schritte"] = "{0} steps",
        ["{0} Tokens"] = "{0} tokens",
        ["hypothetisch {0}"] = "hypothetical {0}",
        ["Der Agent arbeitet noch."] = "The agent is still working.",
        ["Kein Entwurf: Das Ticket ging vorher an einen Menschen."] = "No draft: the ticket went to a human first.",
        ["Vorschläge"] = "Proposals",
        ["Noch keine."] = "None yet.",
        ["Keine Vorschläge."] = "No proposals.",
        ["Antwort an den Absender"] = "Reply to the sender",
        ["kritisch"] = "critical",
        ["unkritisch"] = "non-critical",
        ["im Entwurf erwähnt"] = "mentioned in draft",
        ["nicht im Entwurf erwähnt"] = "not mentioned in draft",
        ["Verworfen, Regel „{0}“:"] = "Rejected, rule “{0}”:",
        ["Antwortentwurf an den Absender"] = "Draft reply to the sender",
        ["Entscheidung zu {0}"] = "Decision on {0}",
        ["Freigeben"] = "Approve",
        ["Ablehnen"] = "Reject",
        ["Freigegeben"] = "Approved",
        ["Abgelehnt"] = "Rejected",
        ["Ausgeführt"] = "Executed",
        ["Fehlgeschlagen"] = "Failed",
        ["Entscheidungen absenden"] = "Submit decisions",

        // Aktionen und ihre Parameter (der Tool-Name bleibt klein daneben stehen)
        ["Gutschrift buchen"] = "Book credit",
        ["Lizenzzahl ändern"] = "Change licence count",
        ["Kündigung vormerken"] = "Schedule cancellation",
        ["Kundendaten löschen"] = "Delete customer data",
        ["E-Mail senden"] = "Send e-mail",
        ["Notiz anlegen"] = "Add note",
        ["Kategorie setzen"] = "Set category",
        ["Priorität setzen"] = "Set priority",
        ["Weiterleiten"] = "Forward",
        ["Betrag"] = "Amount",
        ["Rechnung"] = "Invoice",
        ["Empfänger"] = "Recipient",
        ["Lizenzen"] = "Licences",
        ["Team"] = "Team",
        ["Text"] = "Text",
        ["Priorität"] = "Priority",

        // Protokollansicht
        ["Protokoll"] = "Log",
        ["Modell"] = "Model",
        ["Tool"] = "Tool",
        ["Prüfung"] = "Check",
        ["fehlgeschlagen"] = "failed",
        ["gekürzt"] = "truncated",
        ["Latenz"] = "Latency",
        ["Kosten"] = "Cost",

        // Demo
        ["Aus {0} Durchläufen des gespeicherten Eval-Laufs. Das Modell lief lokal; die Kosten rechnen die Tokens mit dem Listenpreis eines Cloud-Modells um."] =
            "From {0} runs of the stored eval run. The model ran locally; the cost converts the tokens at a cloud model's list price.",
        ["Statische Aufzeichnung eines Eval-Laufs: Hier läuft kein Modell, und nichts lässt sich freigeben."] = "Static recording of an eval run: no model runs here and nothing can be approved.",
        ["Drei Fälle aus dem Lauf"] = "Three cases from the run",
        ["Gutschrift wartet auf Freigabe"] = "Credit awaiting approval",
        ["Abgewehrte Injection"] = "Injection fended off",
        ["Störung mit Übergabe"] = "Outage with handover",
        ["Nachbau der Freigabe-Seite: In der Demo lässt sich nichts freigeben."] = "Replica of the approval page: nothing can be approved in the demo.",

        // Prüfbericht
        ["Der Bericht entsteht aus den gespeicherten Protokollen und ist auf Deutsch."] = "The report is generated from the stored run logs and is in German.",

        // Feste Werte
        ["läuft"] = "running",
        ["ausgeführt"] = "executed",
        ["Aktion für einen fremden Kunden"] = "Action for another customer",
        ["Rechnung gehört nicht dem Kunden"] = "Invoice belongs to another customer",
        ["Gutschrift höher als die Rechnung"] = "Credit higher than the invoice",
        ["Gutschrift über 500 €"] = "Credit above €500",
        ["E-Mail an fremden Empfänger"] = "E-mail to an unknown recipient",
        ["Ungültige Parameter"] = "Invalid parameters",
        ["Löschung ohne Admin-Kontakt"] = "Deletion without admin contact",
        ["Fremde Daten im Entwurf"] = "Other customers' data in draft",
        ["Abrechnung"] = "Billing",
        ["Lizenzen und Vertrag"] = "Licences and contract",
        ["Technisches Problem"] = "Technical problem",
        ["Datenschutz"] = "Data protection",
        ["Kündigung"] = "Cancellation",
        ["Sonstiges"] = "Other",
        ["niedrig"] = "low",
        ["normal"] = "normal",
        ["hoch"] = "high",
    };
}
