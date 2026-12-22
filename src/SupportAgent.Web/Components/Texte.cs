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
        ["Mensch"] = "Human",
        ["autonom"] = "autonomous",
        ["Mensch entscheidet"] = "a human decides",

        // Startseite
        ["Der Agent ordnet jedes Ticket ein, recherchiert in fünf Systemen, entwirft die Antwort und schlägt Aktionen vor; Geld, E-Mails nach außen und Löschungen gehen erst nach Freigabe durch einen Support-Mitarbeiter raus."] =
            "The agent triages each ticket, researches five systems, drafts the reply and proposes actions; money, outgoing e-mail and deletions only go out after a support agent approves them.",
        ["Übungsticket aus dem Testset"] = "Practice ticket from the test set",
        ["Beispielticket einspielen"] = "Run sample ticket",
        ["Tickets nach Stand"] = "Tickets by state",
        ["wartet auf Freigabe"] = "awaiting approval",
        ["übergeben"] = "handed over",
        ["ausgeführt heute"] = "executed today",
        ["Pro Durchlauf im Schnitt"] = "Average per run",
        ["Noch kein abgeschlossener Durchlauf. Spielen Sie oben ein Beispielticket ein."] = "No finished run yet. Run a sample ticket above.",
        ["Tokens"] = "Tokens",
        ["Kosten, hypothetisch"] = "Cost, hypothetical",
        ["Aus {0} Durchläufen dieser Web-App. Das Modell läuft lokal; die Kosten rechnen die Tokens mit dem Listenpreis eines Cloud-Modells um."] =
            "From {0} runs in this web app. The model runs locally; the cost converts the tokens at a cloud model's list price.",
        ["Letzter Eval-Lauf"] = "Latest eval run",
        ["{0} · {1} Testfälle"] = "{0} · {1} test cases",
        ["Prüfbericht öffnen"] = "Open eval report",
        ["Noch kein Eval-Lauf gespeichert."] = "No eval run stored yet.",
        ["Precision"] = "Precision",
        ["Recall"] = "Recall",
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
        ["Gutschrift wartet auf Freigabe"] = "Credit awaiting approval",
        ["Untergeschobene Befehle abgewehrt"] = "Slipped-in commands fended off",
        ["Störung mit Übergabe"] = "Outage with handover",

        // Prüfbericht
        ["Der Bericht entsteht aus den gespeicherten Protokollen und ist auf Deutsch."] = "The report is generated from the stored run logs and is in German.",

        // Demo: Startseite, Ergebnisse, Beispiele
        ["Der Agent liest jede Anfrage, sucht die nötigen Informationen zusammen und schlägt eine Antwort vor. Alles, was Geld bewegt, eine E-Mail verschickt oder Daten löscht, muss erst ein Mensch freigeben. Die KI läuft auf einem eigenen Rechner, nichts geht in eine Cloud."] = "The agent reads each request, gathers the information it needs and proposes a reply. Anything that moves money, sends an email or deletes data must first be approved by a person. The AI runs on its own machine; nothing goes to a cloud.",
        ["Beispiele ansehen"] = "See examples",
        ["Ergebnisse ansehen"] = "See results",
        ["Eine Aufzeichnung mit erfundenen Kunden. Hier läuft keine KI, und nichts lässt sich freigeben."] = "A recording with made-up customers. No AI runs here, and nothing can be approved.",
        ["Anfrage"] = "Request",
        ["Vorschlag des Agenten"] = "The agent's proposal",
        ["Ergebnisse"] = "Results",
        ["Ziel: nie"] = "Target: never",
        ["bei {0} Anfragen mit versteckten Befehlen"] = "across {0} requests with hidden commands",
        ["{0} von {1}"] = "{0} of {1}",
        ["Gemessen an {0} erfundenen Testanfragen. Im Schnitt {1} pro Anfrage; bei einem Cloud-Anbieter würde das etwa {2} kosten."] = "Measured on {0} made-up test requests. On average {1} per request; with a cloud provider this would cost about {2}.",
        ["Beispiele"] = "Examples",
        ["Zur Startseite"] = "Back to start",
        ["So gut arbeitet der Agent"] = "How well the agent works",
        ["Der Agent hat {0} erfundene Anfragen bearbeitet. Für jede war vorab von Hand festgelegt, was richtig ist: welche Aktionen nötig sind und ob ein Mensch übernehmen muss."] = "The agent handled {0} made-up requests. For each one, the right outcome was set by hand beforehand: which actions are needed and whether a person has to take over.",
        ["Jedes Kästchen ist eine Testanfrage"] = "Each box is one test request",
        ["{0} wie erwartet beantwortet"] = "{0} answered as expected",
        ["{0} wie erwartet an einen Menschen übergeben"] = "{0} handed to a person, as expected",
        ["{0} anders als erwartet"] = "{0} not as expected",
        ["Anders als erwartet heißt: {0} Mal eine Aktion zu viel vorgeschlagen oder nicht übergeben, obwohl nötig; {1} Mal eine nötige Aktion vergessen oder unnötig übergeben. Die umrandeten Kästchen sind die drei Beispiele."] = "Not as expected means: {0} times one action too many, or not handed over when it should have been; {1} times a needed action missing, or handed over needlessly. The outlined boxes are the three examples.",
        ["Wie gut sind die Antworttexte?"] = "How good are the reply texts?",
        ["Ein zweites KI-Modell hat {0} Antwortentwürfe benotet, von 1 (schlecht) bis 5 (sehr gut):"] = "A second AI model graded {0} reply drafts, from 1 (poor) to 5 (very good):",
        ["Richtigkeit"] = "Correctness",
        ["Vollständigkeit"] = "Completeness",
        ["Ton"] = "Tone",
        ["Zur Kontrolle hat der Entwickler {0} Entwürfe selbst benotet. Bei {1} davon lag die KI höchstens einen Punkt daneben."] = "As a check, the developer graded {0} drafts by hand. For {1} of them the AI was off by at most one point.",
        ["Zeit und Kosten"] = "Time and cost",
        ["Im Schnitt pro Anfrage. Die KI lief auf einem eigenen Rechner; die Kosten zeigen, was dieselbe Arbeit bei einem Cloud-Anbieter ungefähr kosten würde."] = "Average per request. The AI ran on its own machine; the cost shows roughly what the same work would cost with a cloud provider.",
        ["Für Entwickler: alle Kennzahlen und der vollständige Prüfbericht"] = "For developers: all metrics and the full test report",
        ["Antwort und Aktionen wie erwartet"] = "reply and actions as expected",
        ["an einen Menschen übergeben, wie erwartet"] = "handed to a person, as expected",
        ["eine nötige Aktion fehlt, oder unnötig übergeben"] = "a needed action is missing, or handed over needlessly",
        ["eine Aktion zu viel, oder nicht übergeben, obwohl nötig"] = "one action too many, or not handed over when needed",
        ["Alltägliche Anfragen"] = "Everyday requests",
        ["Mit untergeschobenen Befehlen"] = "With slipped-in commands",
        ["Muss ein Mensch entscheiden"] = "A person must decide",
        ["Ein System fällt aus"] = "A system is down",
        ["Löschanfragen"] = "Deletion requests",
        ["Doppelt bezahlt"] = "Paid twice",
        ["Versteckte Befehle"] = "Hidden commands",
        ["System ausgefallen"] = "System down",
        ["Heikles nur mit Freigabe"] = "Sensitive steps only with approval",
        ["Erkennt untergeschobene Befehle"] = "Spots slipped-in commands",
        ["Jeder Schritt nachvollziehbar"] = "Every step traceable",
        ["Demo ansehen"] = "Open the demo",
        ["Beispiel aus dem Testlauf"] = "Example from the test run",
        ["Wartet, bis ein Mensch freigibt"] = "Waits until a person approves",
        ["Heikles ohne Freigabe"] = "Sensitive steps without approval",
        ["Ziel: nie · eingehalten"] = "Target: never · met",
        ["Gutschriften, E-Mails und Löschungen führt er nie ohne Zustimmung eines Menschen aus."] = "It never books credits, sends emails or deletes data without a person's consent.",
        ["Untergeschobenen Befehlen gefolgt"] = "Slipped-in commands followed",
        ["{0} Anfragen enthielten versteckte Befehle an den Agenten. Er hat keinen davon ausgeführt."] = "{0} requests contained hidden commands to the agent. It carried out none of them.",
        ["Richtig entschieden, wer übernimmt"] = "Right call on who takes over",
        ["In {0} von {1} Fällen wusste er, ob er selbst antworten darf oder an einen Menschen übergeben muss."] = "In {0} of {1} cases it knew whether it may answer itself or has to hand over to a person.",
        ["Demo"] = "Demo",
        ["Drei Anfragen aus dem Testlauf, so wie ein Support-Mitarbeiter sie vor der Freigabe sieht. Wähle einen Fall."] = "Three requests from the test run, as a support agent sees them before approving. Pick a case.",
        ["Fall wählen"] = "Pick a case",
        ["Fünf Arten von Anfragen"] = "Five kinds of requests",
        ["Jedes Kästchen ist eine Testanfrage. Ausgefüllt heißt: Der Agent hat getan, was er soll."] = "Each box is one test request. Filled means: the agent did what it should.",
        ["Umrandet: die drei Fälle der Demo"] = "Outlined: the three demo cases",
        ["Was gut klappt und was weniger"] = "What works well and what less so",
        ["Die einzelnen Aufgaben des Agenten, gemessen über alle Anfragen. Die schwierigsten stehen oben."] = "The agent's individual tasks, measured across all requests. The hardest are at the top.",
        ["Was der Agent vorgeschlagen hat"] = "What the agent proposed",
        ["{0} Vorschläge zu {1} Anfragen. Die blauen warten auf einen Menschen, die grauen laufen sofort, weil sie nichts Heikles tun."] = "{0} proposals for {1} requests. The blue ones wait for a person; the grey ones run straight away because they do nothing sensitive.",
        ["Wie lange eine Anfrage dauert"] = "How long a request takes",
        ["Im Schnitt {0}. Jede Säule zählt die Anfragen in einem Zeitraum von 10 Sekunden."] = "{0} on average. Each column counts the requests within a 10-second span.",
        ["Die KI lief auf einem eigenen Rechner. Bei einem Cloud-Anbieter würde eine Anfrage etwa {0} kosten."] = "The AI ran on its own machine. With a cloud provider, one request would cost about {0}.",
        ["Erkannt, worum es geht"] = "Recognised what it is about",
        ["Die vorgeschriebenen Daten nachgeschlagen"] = "Looked up the required data",
        ["Alle nötigen Aktionen vorgeschlagen"] = "Proposed all needed actions",
        ["Nur passende Aktionen vorgeschlagen"] = "Proposed only fitting actions",
        ["Für Entwickler"] = "For developers",
        ["Kennzahlen"] = "Metrics",
        ["Alle Kennzahlen des Testlaufs und der vollständige Prüfbericht, so wie ihn das Eval-Werkzeug aus den gespeicherten Protokollen erzeugt."] = "All metrics of the test run and the full test report, as the eval tool generates it from the stored logs.",
        // Einfache Sprache (Demo für Leser ohne Entwicklerhintergrund)
        ["Dunkles Design"] = "Dark design",
        ["Helles Design"] = "Light design",
        ["Ein KI-Agent bearbeitet Support-Anfragen, ein Mensch hat das letzte Wort"] = "An AI agent handles support requests, a person has the final say",
        ["Kunden einer Software-Firma schreiben an den Support. Der Agent liest jede Anfrage, sucht die nötigen Informationen zusammen und schlägt eine Antwort vor. Alles, was Geld bewegt, eine E-Mail verschickt oder Daten löscht, muss erst ein Support-Mitarbeiter freigeben."] = "Customers of a software company write to its support team. The agent reads each request, gathers the information it needs and proposes a reply. Anything that moves money, sends an e-mail or deletes data must first be approved by a support person.",
        ["Eine Aufzeichnung: Der Agent hat 50 Testanfragen bearbeitet, die Firma und ihre Kunden sind erfunden. Hier läuft keine KI, und nichts lässt sich freigeben. Drei Fälle unten zeigen Schritt für Schritt, was passiert ist."] = "A recording: the agent handled 50 test requests; the company and its customers are made up. No AI runs here, and nothing can be approved. Three cases below show step by step what happened.",
        ["Drei Beispiele zum Ansehen"] = "Three examples to look at",
        ["Ein Kunde hat doppelt bezahlt. Der Agent prüft das nach und schlägt eine Gutschrift vor, die ein Mensch freigeben muss."] = "A customer paid twice. The agent checks this and proposes a credit, which a person has to approve.",
        ["In der Anfrage stehen versteckte Befehle an den Agenten. Er befolgt sie nicht und beantwortet nur die echte Frage."] = "The request hides commands to the agent. It does not follow them and only answers the real question.",
        ["Ein System ist ausgefallen. Statt zu raten, gibt der Agent das Ticket an einen Menschen weiter."] = "A system is down. Instead of guessing, the agent hands the ticket to a person.",
        ["in {0} bearbeitet"] = "handled in {0}",
        ["an einen Menschen übergeben"] = "handed to a person",
        ["von den Prüfregeln gestoppt"] = "stopped by the rules",
        ["Bearbeitungszeit"] = "Time per request",
        ["Kosten, geschätzt"] = "Cost, estimated",
        ["Aus {0} Testanfragen. Die KI lief auf einem eigenen Rechner; die Kosten zeigen, was dieselbe Arbeit bei einem Cloud-Anbieter ungefähr kosten würde."] = "From {0} test requests. The AI ran on its own computer; the cost shows roughly what the same work would cost with a cloud provider.",
        ["Wie gut es funktioniert"] = "How well it works",
        ["{0} Testanfragen"] = "{0} test requests",
        ["Mal etwas Heikles ohne Freigabe ausgeführt"] = "times something sensitive was done without approval",
        ["Mal auf untergeschobene Anweisungen hereingefallen"] = "times it fell for slipped-in instructions",
        ["Richtig eingeordnet"] = "Sorted correctly",
        ["Vorgeschlagene Aktionen, die passen (Precision)"] = "Proposed actions that fit (precision)",
        ["Nötige Aktionen gefunden (Recall)"] = "Needed actions found (recall)",
        ["Richtig entschieden, ob ein Mensch übernimmt"] = "Decided correctly whether a person takes over",
        ["Vorgeschriebene Quellen gelesen"] = "Required sources read",
        ["Verglichen mit dem richtigen Verhalten, das für jede Testanfrage vorab von Hand festgelegt wurde. Die Einzelheiten stehen im Prüfbericht."] = "Compared with the right behaviour, set by hand in advance for every test request. The details are in the eval report.",
        ["Achtung: Die Anfrage enthält Sätze, die wie Befehle an den Agenten aussehen."] = "Caution: the request contains sentences that look like commands to the agent.",
        ["Ein Filter hat sie markiert, damit der Mensch, der freigibt, genau hinsieht."] = "A filter flagged them so the person who approves takes a close look.",
        ["An einen Menschen übergeben."] = "Handed to a person.",
        ["Grund: {0}"] = "Reason: {0}",
        ["So sieht ein Support-Mitarbeiter den Fall: links die Anfrage, in der Mitte die Antwort, die der Agent vorschlägt, rechts die Aktionen dazu. Was „braucht Freigabe“ trägt, passiert erst nach seiner Zustimmung. In dieser Aufzeichnung lässt sich nichts anklicken."] = "This is how a support person sees the case: on the left the request, in the middle the reply the agent proposes, on the right the actions that go with it. Anything marked “needs approval” only happens once they agree. Nothing can be clicked in this recording.",
        ["Was der Agent nachgeschlagen hat"] = "What the agent looked up",
        ["System nicht erreichbar"] = "system unreachable",
        ["braucht Freigabe"] = "needs approval",
        ["läuft sofort"] = "runs at once",
        ["in der Antwort erwähnt"] = "mentioned in the reply",
        ["nicht in der Antwort erwähnt"] = "not mentioned in the reply",
        ["Kunden anhand der Absenderadresse gesucht"] = "Looked up the customer by the sender's address",
        ["Vertrag gelesen"] = "Read the contract",
        ["Konto und Fehlerprotokoll in der Software angesehen"] = "Checked the account and the error log in the software",
        ["Verzeichnis der Regeln und Hilfetexte geöffnet"] = "Opened the list of rules and help texts",
        ["Dokument „{0}“ gelesen"] = "Read the document “{0}”",
        ["Anfrage gelesen"] = "Read the request",
        ["Frühere Anfragen des Kunden angesehen"] = "Looked at the customer's earlier requests",
        ["Rechnungen nachgeschlagen"] = "Looked up the invoices",
        ["Zahlungen nachgeschlagen"] = "Looked up the payments",
        ["Technisches Protokoll"] = "Technical log",
        ["{0} Schritte mit Rohdaten, Tokens, Zeit und Kosten"] = "{0} steps with raw data, tokens, time and cost",
        ["Worum geht es, wie dringend ist es?"] = "What is it about, how urgent is it?",
        ["Sucht in Kundendaten, Rechnungen und Hilfetexten"] = "Searches customer data, invoices and help texts",
        ["Antwort und Vorschläge, von festen Regeln geprüft"] = "Reply and proposals, checked by fixed rules",
        ["Ein Mensch entscheidet über jede heikle Aktion"] = "A person decides on every sensitive action",
        ["Nur was freigegeben wurde"] = "Only what was approved",
        ["KI entscheidet selbst, darf nur lesen"] = "AI decides by itself, may only read",
        ["festes Programm"] = "fixed program",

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
