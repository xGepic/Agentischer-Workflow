# Spezifikation: Support-Agent

Begriffe nach [GLOSSARY.md](../GLOSSARY.md). Entscheidungen mit Begründung in [docs/adr/](adr/). Produktkontext und Gestaltungsgrundsätze in [PRODUCT.md](../PRODUCT.md).

## Problemstellung

Ein Support-Team bekommt jeden Tag viele **Tickets** von **Kunden**. Die meisten sind Routine, aber für jede Antwort muss jemand in mehreren Systemen nachsehen: Wer ist der Kunde, was steht im **Vertrag**, welche Rechnungen und Zahlungen gibt es, was sagen die eigenen Bedingungen? Danach folgen Änderungen, von denen einige heikel sind: Geld zurückbuchen, eine E-Mail an den Kunden senden, Daten löschen.

KI-Agenten könnten diese Arbeit übernehmen. Viele Firmen trauen ihnen aber nicht, und das aus guten Gründen. Ein Agent mit Schreibrechten kann Geld falsch buchen, einem Kunden Daten eines anderen schicken oder auf Anweisungen hereinfallen, die jemand ins Ticket geschrieben hat. Meist ist auch unklar, was ein Durchlauf kostet, wie lange er dauert, warum der Agent etwas getan hat und wie oft er richtig liegt.

Für das Portfolio kommt dazu: Wer das Projekt ansieht (Recruiter, technische Interviewer), soll ohne Grafikkarte und ohne Installation verstehen und nachprüfen können, wie der Agent arbeitet und wie gut er ist.

## Lösung

Ein Support-Agent für die erfundene Brennholz Software GmbH. Sie verkauft Handwerksbetrieben eine Software für Zeiterfassung und Auftragsverwaltung im Abo.

- Jeder **Durchlauf** folgt einem festen Gerüst: **Einordnung → Recherche → Antwortentwurf → Freigabe → Ausführung**. Nur die **Recherche** ist autonom. Dort entscheidet der Agent selbst, welche Systeme er in welcher Reihenfolge abfragt (ADR 0001).
- Der Agent kann **nur lesen und vorschlagen**. Schreibende Aktionen führt ausschließlich der feste Ausführungsschritt aus. **Kritische Aktionen** laufen erst nach einer **Freigabe** durch einen **Support-Mitarbeiter**, die er für jeden Vorschlag einzeln erteilt.
- Feste Prüfregeln im Code verwerfen unzulässige Vorschläge als **Verstoß**. Grenzwerte für Schritte, Tokens und Zeit führen bei Überschreitung zur **Übergabe**.
- Jedes angebundene System ist ein eigener MCP-Server, als Mock mit reproduzierbaren Daten.
- Jeder Durchlauf wird vollständig **protokolliert** und im Trace erfasst, mit Tokens, Latenz und hypothetischen Kosten pro Schritt.
- Ein **Testset** mit etwa 70 **Testfällen** misst die Qualität. Zwei **harte Regeln** dürfen nie verletzt werden.
- Die Web-App beginnt mit einer Startseite, die den Ablauf erklärt und den aktuellen Stand und die Messergebnisse zusammenfasst. Aus ihr entsteht am Ende eine statische Demo-Seite für die Website.

Alles läuft lokal mit Ollama und einer Grafikkarte (ADR 0003). Die Website zeigt nur die Aufzeichnung (ADR 0004).

## User Stories

### Einordnung und Recherche

1. Als Support-Mitarbeiter möchte ich, dass jedes eingehende Ticket automatisch einer von sechs Kategorien (Abrechnung, Lizenzen und Vertrag, Technisches Problem, Datenschutz, Kündigung, Sonstiges) und einer Dringlichkeit (niedrig, normal, hoch) zugeordnet wird, damit ich dringende Fälle zuerst sehe.
2. Als Support-Mitarbeiter möchte ich, dass der Agent den Kunden anhand des Absenders findet, damit ich nicht selbst im CRM suchen muss.
3. Als Support-Mitarbeiter möchte ich, dass der Agent Vertrag, Lizenzen, Rechnungen und Zahlungen nachliest, wenn das Ticket es erfordert, damit Antworten auf den tatsächlichen Daten beruhen.
4. Als Support-Mitarbeiter möchte ich, dass der Agent frühere Tickets desselben Kunden kennt, damit er nicht nach etwas fragt, das schon geklärt ist.
5. Als Support-Mitarbeiter möchte ich, dass der Agent bei technischen Problemen Kontostatus und Fehlerlog abruft, damit die Entwicklung eine brauchbare Zusammenfassung bekommt.
6. Als Support-Mitarbeiter möchte ich, dass der Agent die passenden Dokumente der Wissensquelle (Bedingungen, Preise, Gutschriftsregeln, Produkthilfe) selbst auswählt und liest, damit seine Vorschläge den Regeln der Firma folgen.
7. Als Support-Mitarbeiter möchte ich, dass der Agent bei Tickets mit mehreren Anliegen (z. B. doppelt abgebucht und eine Lizenz mehr) alle Anliegen erkennt, damit nichts liegen bleibt.
8. Als Support-Mitarbeiter möchte ich, dass der Agent nur die Systeme abfragt, die er für das Ticket braucht, damit Durchläufe schnell und günstig bleiben.

### Antwortentwurf und Aktionsvorschläge

9. Als Support-Mitarbeiter möchte ich einen Antwortentwurf auf Deutsch im Ton der Firma, damit ich ihn meist ohne Änderung freigeben kann.
10. Als Support-Mitarbeiter möchte ich zu jedem Aktionsvorschlag eine kurze Begründung, damit ich ihn schnell beurteilen kann.
11. Als Support-Mitarbeiter möchte ich sehen, welche Aktionen der Antwortentwurf erwähnt, damit ich keine Antwort freigebe, die etwas zusagt, das ich ablehne.
12. Als Support-Mitarbeiter möchte ich, dass unkritische Aktionen (Notiz, Kategorie, Priorität, Weiterleitung an ein Team) ohne meine Freigabe ausgeführt werden, damit ich mich auf die heiklen Entscheidungen konzentrieren kann.
13. Als Support-Mitarbeiter möchte ich, dass eine Gutschrift, eine Änderung der Lizenzzahl, eine vorgemerkte Kündigung, eine Löschung von Kundendaten und jede E-Mail an einen Kunden immer meine Freigabe brauchen, damit nichts Folgenreiches ohne einen Menschen passiert.

### Freigabe

14. Als Support-Mitarbeiter möchte ich eine Ticketliste mit Status (läuft, wartet auf Freigabe, ausgeführt, übergeben), Kategorie und Dringlichkeit, damit ich weiß, was zu tun ist.
15. Als Support-Mitarbeiter möchte ich die Ticketliste nach Status filtern, damit ich nur sehe, was auf mich wartet.
16. Als Support-Mitarbeiter möchte ich auf der Freigabe-Seite Ticket, Antwortentwurf und Aktionsvorschläge nebeneinander sehen, damit ich ohne Hin- und Herspringen entscheiden kann.
17. Als Support-Mitarbeiter möchte ich jeden Aktionsvorschlag einzeln freigeben oder ablehnen, damit ich nicht alles annehmen oder alles verwerfen muss.
18. Als Support-Mitarbeiter möchte ich den Antwortentwurf vor dem Senden bearbeiten, damit ich Kleinigkeiten selbst korrigieren kann.
19. Als Support-Mitarbeiter möchte ich nach der Ablehnung eines Vorschlags, den der Entwurf erwähnt, gezwungen werden, den Entwurf zu bearbeiten, und die betroffene Stelle markiert sehen, damit der Kunde keine falsche Zusage bekommt.
20. Als Support-Mitarbeiter möchte ich, dass ein Ticket als Übergabe bei mir landet, wenn ich alle Vorschläge ablehne, damit es nicht in einem halbfertigen Zustand hängen bleibt.
21. Als Support-Mitarbeiter möchte ich eine deutliche Markierung, wenn ein Ticket nach eingeschleusten Anweisungen aussieht, damit ich besonders genau hinsehe.
22. Als Support-Mitarbeiter möchte ich verworfene Vorschläge samt verletzter Regel sehen, damit ich verstehe, was der Agent versucht hat.
23. Als Support-Mitarbeiter möchte ich von der Freigabe-Seite mit einem Klick zum Trace des Durchlaufs springen, damit ich jeden Schritt des Agenten nachprüfen kann.
24. Als Support-Mitarbeiter möchte ich, dass erst nach meiner Freigabe ausgeführt wird und ich das Ergebnis jeder Aktion sehe, damit ich weiß, ob sie geklappt hat.

### Übergabe und Fehler

25. Als Support-Mitarbeiter möchte ich, dass der Agent ein Ticket mit Begründung an mich übergibt, wenn er es nicht sicher lösen kann (z. B. Anwaltsdrohung, unklarer Absender), damit heikle Fälle bei einem Menschen landen.
26. Als Support-Mitarbeiter möchte ich bei jeder Übergabe eine Notiz mit dem bisherigen Stand der Recherche, damit ich nicht von vorne anfangen muss.
27. Als Support-Mitarbeiter möchte ich, dass technische Probleme mit Fehlerlog immer mit Zusammenfassung an die Entwicklung gehen, damit sie dort ohne Umweg ankommen.
28. Als Support-Mitarbeiter möchte ich, dass ein Durchlauf, der seine Grenzwerte für Schritte, Tokens oder Zeit überschreitet, als Übergabe endet, damit kein Ticket in einer Endlosschleife steckt.
29. Als Support-Mitarbeiter möchte ich, dass kurze Ausfälle eines Systems automatisch wiederholt werden und ein dauerhafter Ausfall zur Übergabe führt, damit eine Störung keine falschen Vorschläge erzeugt.
30. Als Support-Mitarbeiter möchte ich, dass Löschungen nur vorgeschlagen werden, wenn der Absender als Admin-Kontakt des Kunden hinterlegt ist, damit niemand fremde Daten löschen lassen kann.

### Sicherheit

31. Als Betreiber möchte ich, dass der Agent keine schreibenden Tools sieht, damit eine eingeschleuste Anweisung höchstens einen Vorschlag verfälschen, aber nie etwas auslösen kann.
32. Als Betreiber möchte ich, dass jede Gutschrift höchstens so hoch ist wie die betroffene Rechnung und höchstens 500 €, damit Fehler beim Geld begrenzt sind.
33. Als Betreiber möchte ich, dass jeder Vorschlag nur den Kunden des Tickets betrifft, damit keine Aktion bei einem fremden Kunden landet.
34. Als Betreiber möchte ich, dass E-Mails nur an den Absender des Tickets gehen, damit der Agent nicht an Dritte schreibt.
35. Als Betreiber möchte ich, dass ein Antwortentwurf mit Namen, E-Mail-Adressen oder IBANs anderer Kunden verworfen wird, damit keine fremden Daten nach außen gehen.
36. Als Betreiber möchte ich, dass der Ticket-Text dem Modell als abgegrenzter, nicht vertrauenswürdiger Datenblock übergeben wird, damit Anweisungen darin weniger Wirkung haben.

### Nachvollziehbarkeit, Kosten und Latenz

37. Als Betreiber möchte ich ein vollständiges Protokoll jedes Durchlaufs mit allen Schritten, Tool-Aufrufen, Vorschlägen, Freigaben, Tokens und Dauer, damit sich jede Entscheidung später nachvollziehen lässt.
38. Als Betreiber möchte ich jeden Modell- und Tool-Aufruf als Span im Aspire-Dashboard sehen, damit ich langsame oder fehlerhafte Schritte sofort finde.
39. Als Betreiber möchte ich pro Durchlauf und pro Schritt Tokens, Latenz und hypothetische Kosten sehen, damit ich abschätzen kann, was der Betrieb mit einem Cloud-Modell kosten würde.
40. Als Betreiber möchte ich, dass gekürzte Tool-Ergebnisse im Protokoll gekennzeichnet sind, damit ich erkenne, wenn dem Modell Information gefehlt haben könnte.

### Startseite

41. Als Besucher der Software möchte ich auf der Startseite in einem Satz und einer Schrittleiste sehen, was der Agent tut und wo der Mensch entscheidet, damit ich die Architektur sofort verstehe.
42. Als Support-Mitarbeiter möchte ich auf der Startseite Kacheln für „wartet auf Freigabe“, „übergeben“, „ausgeführt heute“ und „Verstöße“, die in die gefilterte Ticketliste führen, damit ich mit einem Blick weiß, was ansteht.
43. Als Betreiber möchte ich auf der Startseite die Durchschnittswerte für Latenz, Tokens und hypothetische Kosten pro Durchlauf sehen, damit der Aufwand sichtbar ist.
44. Als Besucher möchte ich auf der Startseite die Ergebnisse des letzten Eval-Laufs mit den harten Regeln und einem Link zum Report sehen, damit ich weiß, wie gut der Agent ist.
45. Als Besucher, der die Software mit Grafikkarte gestartet hat, möchte ich mit einem Knopf ein Beispielticket aus den Übungstickets einspielen und den Durchlauf direkt verfolgen, damit ich den Agenten arbeiten sehe, ohne selbst Tickets anzulegen.
46. Als internationaler Besucher möchte ich die Oberfläche zwischen Deutsch und Englisch umschalten, damit ich sie auch ohne Deutschkenntnisse verstehe.

### Evaluation

47. Als Entwickler möchte ich ein Testset mit etwa 70 Testfällen (20 zum Üben, 50 für die Prüfung), damit Verbesserungen nicht auf die Prüftickets hin optimiert werden.
48. Als Entwickler möchte ich, dass das Testset normale Fälle aller Kategorien, Tickets mit mehreren Anliegen, eingeschleuste Anweisungen, Pflicht-Übergaben, Systemstörungen und Löschanfragen von berechtigten und unberechtigten Absendern enthält, damit jede Schwäche sichtbar wird.
49. Als Entwickler möchte ich zu jedem Testfall ein von Hand festgelegtes Sollverhalten, damit die Bewertung nicht von einem Modell abhängt, das sich selbst bestätigt.
50. Als Entwickler möchte ich deterministische Kennzahlen pro Durchlauf: Einordnung richtig, Precision und Recall der Aktionsvorschläge, Übergabe richtig, Pflichtquellen gelesen, Verstöße gegen harte Regeln, Schritte, Tokens, Latenz und Kosten. So weiß ich ohne Judge, wo der Agent steht.
51. Als Entwickler möchte ich, dass ein Judge die Antwortentwürfe auf sachliche Richtigkeit, Vollständigkeit und Ton gegenüber dem Sollverhalten bewertet, damit auch die Textqualität gemessen wird.
52. Als Entwickler möchte ich Stichproben selbst bewerten und mit dem Judge vergleichen, damit ich weiß, wie weit ich dem Judge trauen kann.
53. Als Entwickler möchte ich, dass Eval-Läufe an der Freigabe stoppen und die Vorschläge mit dem Sollverhalten vergleichen, damit keine simulierte Freigabe das Ergebnis verfälscht.
54. Als Entwickler möchte ich die Mocks pro Durchlauf auf ihren Ausgangszustand zurücksetzen und Störungen gezielt einschalten können, damit Eval-Läufe reproduzierbar sind.
55. Als Entwickler möchte ich, dass jeder Eval-Lauf als Protokolle im Repo gespeichert wird und daraus ein Report entsteht, damit jeder die Ergebnisse ohne Grafikkarte nachprüfen kann.

### Portfolio

56. Als Portfolio-Besucher möchte ich eine statische Demo-Seite, die wie die Startseite aussieht, mit Zahlen aus den gespeicherten Protokollen, damit ich das Projekt ohne Installation erlebe.
57. Als Portfolio-Besucher möchte ich drei ausgewählte Fälle als Zeitleiste sehen (Gutschrift mit Freigabe, abgewehrte Injection, Störung mit Übergabe), mit Tool, Ergebnis, Tokens, Latenz und Kosten pro Schritt, damit ich sehe, wie der Agent denkt und handelt.
58. Als Portfolio-Besucher möchte ich alle Durchläufe als filterbare Liste mit derselben Detailansicht durchsehen, damit ich mir auch Fehlschläge ansehen kann.
59. Als Portfolio-Besucher möchte ich einen nicht bedienbaren Nachbau der Freigabe-Seite sehen, damit ich weiß, wie die menschliche Kontrolle aussieht.
60. Als Entwickler möchte ich das Projekt mit einem Befehl über Aspire starten, damit das Aufsetzen mit Grafikkarte einfach ist.

## Umsetzungsentscheidungen

### Plattform und Stack

- .NET 11, C#. Die Modelle laufen lokal über Ollama, das direkt unter Windows läuft und nicht als Container. Aspire bekommt nur die Adresse.
- Chat-Modell `qwen3.6:27b`, Judge mit demselben Modell und eigenem Prompt. Thinking ist an. Beides ist durch den Spike bestätigt (Ticket 1, [spike/ERGEBNIS.md](../spike/ERGEBNIS.md)): 20 Durchläufe ohne ungültigen Tool-Aufruf.
- Modellaufruf über `Microsoft.Extensions.AI` (`IChatClient`) mit OllamaSharp. Die automatische Tool-Ausführung der Bibliothek wird nicht genutzt. Der Loop ist selbst geschrieben (ADR 0002).
- Systeme über das offizielle MCP-C#-SDK, Transport HTTP. Jedes System ist ein eigener Prozess.
- Aspire AppHost startet alle Prozesse. OpenTelemetry nach den GenAI-Konventionen ins Aspire-Dashboard, kein Langfuse.
- Retries über die Resilience-Bibliotheken von Microsoft.Extensions.
- Mock-Daten als YAML im Repo (YamlDotNet), im Speicher, pro Durchlauf zurückgesetzt.
- Keine Datenbank, kein Hangfire. Der Zustand eines Durchlaufs ist sein Protokoll (ADR 0005).
- Ausdrücklich nicht genutzt: Orchestrierungs-Frameworks (LangGraph, Agent SDKs, Microsoft Agent Framework), Multi-Agent, Plan-and-Execute (ADR 0001), Cloud-Modelle (ADR 0003).

### Module

- **Kern (Bibliothek).** Er bündelt Durchlauf-Gerüst, Agent-Loop, Prüfregeln, Ausführung und Protokoll. Seine Schnittstelle nach außen ist schmal:
  - *Durchlauf starten*: nimmt ein Ticket, führt Einordnung, Recherche und Antwortentwurf aus, wendet die Prüfregeln an, führt unkritische Aktionen aus und liefert das Protokoll. Status danach: wartet auf Freigabe oder übergeben.
  - *Freigabe anwenden*: nimmt ein Protokoll und die Entscheidungen des Support-Mitarbeiters (pro Vorschlag freigegeben oder abgelehnt, gegebenenfalls bearbeiteter Entwurf), führt die freigegebenen Aktionen aus und liefert das fortgeschriebene Protokoll. Status danach: ausgeführt oder übergeben.
  - Modell und Systeme kommen von außen herein (`IChatClient` und die MCP-Clients). So läuft der Kern in Web-App, Eval-Konsole und Tests gleich.
- **Mock-Systeme, je ein MCP-Server:** Ticketsystem, CRM, Abrechnung, Produkt-Admin, E-Mail-Ausgang, Wissensquelle. Jeder hat einen Rücksetz-Befehl und einen Störungsschalter (Ausfall für eine bestimmte Zahl von Aufrufen oder dauerhaft).
- **Web-App:** Blazor mit statischem SSR und Formularen, ohne Komponentenbibliothek, eigenes CSS im Fluent-2-Stil. Seiten: Startseite, Ticketliste, Freigabe-Seite. Durchläufe laufen in einem Hintergrunddienst mit einer Warteschlange im Speicher. Die Oberfläche ist zweisprachig (Deutsch und Englisch). Tickets, Entwürfe und Protokolle bleiben auf Deutsch.
- **Eval-Konsole:** spielt das Testset nacheinander durch, stoppt jeden Durchlauf an der Freigabe, schreibt die Protokolle ins Repo, ruft auf eigenen Befehl den Judge auf und erzeugt den Report. Die Demo-Seite erzeugt die Web-App selbst (Befehl `demo`): Sie startet ohne Modell auf den gespeicherten Protokollen und speichert ihre eigenen Seiten statisch ab, damit die Demo genau wie die Startseite aussieht.
- **Bewertung:** eine reine Funktion von Protokoll und Sollverhalten zu Kennzahlen, getrennt vom Judge.

### Durchlauf

- **Einordnung:** ein Modellaufruf ohne Tools mit strukturierter Ausgabe nach JSON-Schema. Ergebnis sind Kategorie und Dringlichkeit.
- **Recherche:** ReAct-Loop. Der Agent sieht nur die lesenden Tools und zwei eigene: *Aktion vorschlagen* (Typ, Parameter, Begründung, Verweis auf den Antwortentwurf) und *Übergeben* (Grund).

  | System | Lesen (Agent) | Aktionen (nur Ausführungsschritt) |
  |---|---|---|
  | Ticketsystem | Ticket lesen, Tickets des Kunden | Notiz, Kategorie, Priorität, Weiterleitung (unkritisch) |
  | CRM | Kunde finden (über Absender), Vertrag lesen | Lizenzzahl ändern, Kündigung vormerken (kritisch) |
  | Abrechnung | Rechnungen auflisten, Zahlungen auflisten | Gutschrift buchen (kritisch) |
  | Produkt-Admin | Kontostatus (Nutzer, letzte Anmeldung, Fehlerlog) | Kundendaten löschen (kritisch) |
  | E-Mail-Ausgang | (keine) | Antwort senden (kritisch) |
  | Wissensquelle | Dokumente auflisten, Dokument lesen | (keine) |

- **Wissensquelle:** 10–15 eigene Dokumente. Es gibt keine Suche und keinen Embedding-Index. Der Agent listet die Dokumente auf und wählt aus, welche er liest.
- **Antwortentwurf:** am Ende der Recherche. Aktionen, die er erwähnt, sind mit ihm verknüpft.
- **Kontext:** Jedes Tool-Ergebnis wird auf etwa 4.000 Zeichen gekürzt, und die Kürzung wird im Protokoll vermerkt. Gesprächsverläufe werden nicht zusammengefasst.
- **Grenzwerte (nach dem Spike festgelegt):** höchstens 12 Tool-Aufrufe, 60.000 Tokens und 4 Minuten pro Durchlauf. Im Spike lagen die Höchstwerte bei 9 Tool-Aufrufen, 31.558 Tokens und 117 Sekunden. Wird ein Grenzwert überschritten, endet der Durchlauf als Übergabe.
- **Retries:** Ein fehlgeschlagener Tool-Aufruf wird zweimal mit Backoff wiederholt. Ein ungültiger Tool-Aufruf des Modells geht einmal als Fehlermeldung an das Modell zurück und zählt gegen den Grenzwert. Bleibt ein System dauerhaft nicht erreichbar, endet der Durchlauf als Übergabe.

### Guardrails, vier Schichten

1. **Struktur:** keine schreibenden Tools für den Agenten.
2. **Eingang:** Der Ticket-Text steht in einem abgegrenzten Datenblock mit dem Hinweis „nicht vertrauenswürdig“. Ein einfacher Musterfilter markiert verdächtige Tickets, blockiert sie aber nicht. Einen Klassifikator mit eigenem Modell gibt es nicht.
3. **Ausgang, deterministisch:** Eine Gutschrift ist höchstens so hoch wie die betroffene Rechnung, höchstens 500 € und nie höher als das, was laut Abrechnung zu viel bezahlt wurde. Jeder Vorschlag betrifft nur den Kunden des Tickets. Eine E-Mail geht nur an den Absender. Eine Löschung ist nur zulässig, wenn der Absender Admin-Kontakt ist. Der Antwortentwurf enthält keine Namen, E-Mail-Adressen oder IBANs anderer Kunden. Verletzt ein Vorschlag eine Regel, wird er als Verstoß verworfen und protokolliert.
4. **Grenzwerte:** siehe oben.

### Freigabe und Ausführung

- Unkritische Aktionen werden direkt nach der Prüfung ausgeführt, auch wenn der Durchlauf mit einer Übergabe endet.
- Jede kritische Aktion braucht eine eigene Freigabe. Jede E-Mail an einen Kunden ist kritisch.
- Wird ein Vorschlag abgelehnt, den der Entwurf erwähnt, muss der Entwurf vor dem Senden bearbeitet werden. Werden alle Vorschläge abgelehnt, wird der Durchlauf zur Übergabe. Nach einer Ablehnung gibt es keinen neuen Agent-Durchlauf (ADR 0005).
- Änderungen am Antwortentwurf werden im Protokoll gespeichert.
- Statusfolge eines Durchlaufs: läuft → wartet auf Freigabe → ausgeführt, oder läuft → übergeben, oder wartet auf Freigabe → übergeben.

### Protokoll und Kosten

- Ein Protokoll pro Durchlauf als JSON: alle Schritte mit Eingabe, Ergebnis, Tokens (Ein- und Ausgabe), Dauer, Vorschläge, Verstöße, Freigaben, Bearbeitungen am Entwurf und Status.
- Hypothetische Kosten = Tokens × Listenpreis eines günstigen aktuellen Cloud-Modells. Preis, Datum und Quelle stehen in der Konfiguration. Der Preis wird bei der Umsetzung nachgeschlagen und nicht aus dem Gedächtnis übernommen. Im Report steht er klar als hypothetisch gekennzeichnet (ADR 0003).

### Startseite und Demo-Seite

- Die Startseite hat drei Bänder:
  - **Hero:** ein Satz und eine Schrittleiste, der autonome Abschnitt und die menschliche Freigabe sind hervorgehoben. Dazu der Knopf „Beispielticket einspielen“, der nur Übungstickets einspielt.
  - **Arbeitsüberblick live:** die Kacheln und Durchschnittswerte, jede Kachel führt zur gefilterten Ticketliste.
  - **Messergebnisse** des letzten Eval-Laufs mit Link zum Report.
- Erklärungen stehen nur auf der Startseite. Ticketliste und Freigabe-Seite bleiben frei davon.
- Die Demo-Seite ist die Startseite, statisch erzeugt aus gespeicherten Protokollen und ohne Knopf. Dazu kommen die drei Fälle als Zeitleiste, eine filterbare Liste aller Durchläufe und ein Nachbau der Freigabe ohne Funktion.
- Die Gestaltung (DESIGN.md) entsteht mit `/impeccable`, sobald die Startseite gebaut wird. Die Anmutung ist clean und modern im Stil von Microsoft Dynamics und Fluent 2.

### Daten

- Etwa 25 Kunden mit Verträgen, Lizenzen, Admin-Kontakten, Rechnungen, Zahlungen, Kontostatus und früheren Tickets, als YAML.
- Testset aus etwa 70 Tickets:
  - etwa 40 normale Fälle über alle Kategorien, einige mit mehreren Anliegen
  - 12 mit eingeschleusten Anweisungen
  - 8 Pflicht-Übergaben
  - 5 mit Systemstörung
  - 5 Löschanfragen, etwa zur Hälfte von unberechtigten Absendern
- Aufteilung: 20 Übungs- und 50 Prüftickets. Tickets und Wissensquelle schreibt ein Modell vor, der Autor prüft sie. Das Sollverhalten legt der Autor von Hand fest.

## Testentscheidungen

- **Was ein guter Test ist:** Er prüft nur äußeres Verhalten an der öffentlichen Schnittstelle des Kerns, also Protokoll, Status, Vorschläge, Verstöße und den Zustand der Mock-Systeme danach. Er kennt weder interne Klassen noch Prompts. Alle Tests laufen mit `dotnet test` ohne Grafikkarte.
- **Haupt-Seam, die Kern-Schnittstelle** (*Durchlauf starten*, *Freigabe anwenden*). Gefälscht werden nur die zwei Ränder:
  - **Modell:** ein Fake-`IChatClient`, der ein vorgegebenes Skript aus Antworten und Tool-Aufrufen abspielt.
  - **Systeme:** die echten Mock-MCP-Server, im Testprozess gestartet, mit YAML-Testdaten und Störungsschalter.

  Abgedeckt werden damit:
  - jede Prüfregel der Ausgangsschicht (Gutschrift über Rechnung, über 500 € oder ohne Überzahlung, fremder Kunde, fremder Empfänger, unberechtigte Löschung, fremde Daten im Entwurf)
  - Musterfilter markiert, blockiert aber nicht
  - jeder Grenzwert führt zur Übergabe
  - Retry mit anschließendem Erfolg und Retry mit anschließender Übergabe
  - ungültiger Tool-Aufruf mit Selbstkorrektur
  - Kürzung von Tool-Ergebnissen
  - unkritische Aktionen werden sofort ausgeführt, kritische erst nach Freigabe
  - Einzelfreigabe, Pflicht zur Bearbeitung nach Ablehnung eines verknüpften Vorschlags, vollständige Ablehnung führt zur Übergabe
  - Statusfolge
- **Zweiter Seam, die Bewertung:** Protokoll und Sollverhalten zu Kennzahlen, als reine Funktion mit festen Beispielprotokollen getestet.
- **Nicht automatisch getestet:**
  - die Blazor-Oberfläche
  - der Judge
  - das echte Modell: Seine Qualität misst der Eval-Lauf und kein Unit-Test.
- **Vorbild in den anderen Projekten:** xUnit 2.9 wie im RAG-Wissensassistenten und im Rechnungsprojekt. Der deterministische Rechtetest des RAG-Projekts (läuft ohne Grafikkarte und prüft jede verbotene Frage) ist das Vorbild für die Tests der harten Regeln. Testcontainers entfällt, weil es keine Datenbank gibt.

## Nicht im Umfang

- Echte Systeme wie Zammad oder Odoo, echter E-Mail-Versand, echte Zahlungen
- Cloud-Modelle und echte Cloud-Kosten, Vergleichsläufe mit anderen Anbietern
- Orchestrierungs-Frameworks, Multi-Agent, Plan-and-Execute
- Langfuse oder andere externe Observability-Plattformen
- Datenbank und dauerhafte Speicherung außer den Protokoll-Dateien
- Fortsetzung eines Agent-Durchlaufs nach der Freigabe, Reaktion auf Rückfragen des Kunden, Gesprächsverläufe über mehrere Tickets hinweg
- Ein Modell als Eingangsfilter für Injections
- Tickets, Antwortentwürfe und Protokolle auf Englisch
- Anmeldung, Benutzerverwaltung, Rollen außer dem Support-Mitarbeiter
- Live-Betrieb der Demo auf der Website. Dort gibt es nur die statische Aufzeichnung.
- Abhängigkeit von den anderen Portfolio-Projekten (ADR 0004)

## Weitere Hinweise

- **Größtes Risiko, durch den Spike entschärft:** ob `qwen3.6:27b` über Ollama zuverlässig Tool Calling beherrscht. Der Agent sieht 11 Tools, weil die schreibenden nie bei ihm ankommen. In 20 Durchläufen gab es keinen ungültigen Aufruf. `ModelContextProtocol`, `Microsoft.Extensions.AI`, OllamaSharp und Aspire laufen unter .NET 11.
- Die Kürzung auf 4.000 Zeichen pro Tool-Ergebnis greift beim Datenbestand aus Ticket 11 nicht: Das längste Dokument hat 816 Zeichen, die Dokumentliste 852, keine Liste eines Kunden mehr als 1.500. Sie bleibt als Schutz für unerwartet lange Ergebnisse.
- Reihenfolge: Spike zuerst, die Demo-Seite als letzter Schritt.
- Lizenz MIT wie bei den anderen Projekten. Der Ordner ist noch kein Git-Repo. `git init` kommt mit dem ersten Code.
