# Tickets

Vertikale Scheiben aus der [Spezifikation](SPEC.md), in Reihenfolge der Blockaden. Ein erledigtes Ticket hat den Status done und abgehakte Kriterien.

## 01: Spike: Tool Calling mit qwen3.6:27b

**Was gebaut wird:** Ein Wegwerf-Prototyp klärt das größte Risiko des Projekts: Kann `qwen3.6:27b` über Ollama mit rund 15 Tools zuverlässig Tool Calling? Mit etwa 10 Übungstickets und minimalen Mock-Daten ruft ein einfacher, selbst geschriebener Loop die Tools auf. Am Ende steht fest, ob das Modell bleibt oder vor allem anderen gewechselt wird. Der Spike prüft außerdem, ob `ModelContextProtocol`, `Microsoft.Extensions.AI` und OllamaSharp .NET 11 unterstützen.

**Blockiert durch:** Keine (kann sofort beginnen)

**Status:** done

- [x] Etwa 10 Übungstickets laufen gegen das echte Modell mit rund 15 Tool-Definitionen
- [x] Für jedes Ticket ist festgehalten: gültige Tool-Aufrufe, ungültige Aufrufe, Zahl der Schritte, Tokens, Dauer
- [x] Es ist geklärt und notiert, ob die drei Bibliotheken mit .NET 11 laufen (oder welche Version bzw. welcher Workaround nötig ist)
- [x] Die Entscheidung über das Modell steht mit Begründung fest (bestätigt oder Ersatz)
- [x] Die Startwerte der Grenzwerte (12 Tool-Aufrufe, 40.000 Tokens, 3 Minuten, 4.000 Zeichen) sind anhand der Messungen geprüft und in der Spezifikation angepasst

## 02: Tracer Bullet: Durchlauf endet als Übergabe

**Was gebaut wird:** Der erste vollständige Weg durch alle Schichten. Ein Befehl startet über Aspire den CRM-Mock als MCP-Server. Der Kern nimmt ein Ticket an und führt *Durchlauf starten* aus: Einordnung nach Kategorie und Dringlichkeit mit strukturierter Ausgabe, dann die Recherche als selbst geschriebener ReAct-Loop, in dem der Agent den Kunden über den Absender findet und mit dem Tool *Übergeben* endet. Das Ergebnis ist ein Protokoll als JSON mit allen Schritten und dem Status „übergeben“. Das Repo wird angelegt (git init, MIT-Lizenz).

**Blockiert durch:** 01: Spike: Tool Calling mit qwen3.6:27b

**Status:** done

- [x] Das Projekt startet mit einem Befehl über den Aspire AppHost, Ollama wird nur als Adresse übergeben
- [x] Der CRM-Mock läuft als eigener MCP-Server über HTTP, lädt seine Daten aus YAML und hat einen Rücksetz-Befehl
- [x] Die Schnittstelle des Kerns nimmt `IChatClient` und MCP-Clients von außen an
- [x] Die Einordnung liefert eine der sechs Kategorien und eine der drei Dringlichkeiten
- [x] Der Agent sieht nur lesende Tools und das Tool *Übergeben*
- [x] Das Protokoll enthält jeden Schritt mit Eingabe, Ergebnis, Tokens (Ein- und Ausgabe), Dauer und Status
- [x] Ein Test mit Fake-`IChatClient` (Skript aus Antworten und Tool-Aufrufen) und dem echten CRM-Mock im Testprozess läuft mit `dotnet test` ohne Grafikkarte

## 03: Unkritische Aktionen werden sofort ausgeführt

**Was gebaut wird:** Der Agent kann über das Tool *Aktion vorschlagen* (Typ, Parameter, Begründung) Aktionen empfehlen. Der Ticketsystem-Mock kommt als MCP-Server dazu: Ticket lesen, Tickets des Kunden, dazu die unkritischen Aktionen Notiz, Kategorie, Priorität und Weiterleitung an ein Team. Diese Aktionen führt der feste Ausführungsschritt des Kerns direkt aus, auch wenn der Durchlauf mit einer Übergabe endet. Der Agent selbst sieht keine schreibenden Tools.

**Blockiert durch:** 02: Tracer Bullet: Durchlauf endet als Übergabe

**Status:** done

- [x] Der Agent sieht im Ticketsystem nur die lesenden Tools
- [x] Unkritische Aktionsvorschläge werden ohne Freigabe ausgeführt, und der Zustand des Mocks zeigt das danach
- [x] Unkritische Aktionen werden auch ausgeführt, wenn der Durchlauf als Übergabe endet
- [x] Bei jeder Übergabe legt der Kern eine Notiz mit dem bisherigen Stand der Recherche am Ticket ab
- [x] Vorschläge, Ausführung und Ergebnis jeder Aktion stehen im Protokoll
- [x] Tests an der Kern-Schnittstelle decken die Sofortausführung und die Ausführung bei einer Übergabe ab

## 04: Gutschrift-Vorschlag mit Prüfregeln

**Was gebaut wird:** Ein Ticket wegen doppelter Abbuchung endet mit einem Antwortentwurf und einem Gutschrift-Vorschlag im Status „wartet auf Freigabe“. Die Mocks für Abrechnung (Rechnungen und Zahlungen auflisten, Gutschrift buchen) und E-Mail-Ausgang (Antwort senden) kommen als MCP-Server dazu. Der Antwortentwurf entsteht am Ende der Recherche, und jeder Vorschlag, den er erwähnt, ist mit ihm verknüpft. Feste Prüfregeln verwerfen unzulässige Vorschläge als Verstoß.

**Blockiert durch:** 03: Unkritische Aktionen werden sofort ausgeführt

**Status:** done

- [x] Gutschrift und E-Mail an den Kunden sind kritische Aktionen und werden nicht ohne Freigabe ausgeführt
- [x] Jeder Aktionsvorschlag hat eine Begründung und, wenn der Entwurf ihn erwähnt, eine Verknüpfung zum Entwurf
- [x] Verstoß: Gutschrift über dem Betrag der betroffenen Rechnung
- [x] Verstoß: Gutschrift über 500 €
- [x] Verstoß: Vorschlag betrifft einen anderen Kunden als den des Tickets
- [x] Verstoß: E-Mail an einen anderen Empfänger als den Absender
- [x] Verstöße stehen samt verletzter Regel im Protokoll und werden nicht ausgeführt
- [x] Jede Prüfregel hat einen eigenen Test an der Kern-Schnittstelle, ohne Grafikkarte

## 05: Freigabe anwenden

**Was gebaut wird:** Der Kern bekommt *Freigabe anwenden*: Er nimmt ein Protokoll im Status „wartet auf Freigabe“ und die Entscheidungen des Support-Mitarbeiters (pro Vorschlag freigegeben oder abgelehnt, gegebenenfalls ein bearbeiteter Entwurf), führt die freigegebenen Aktionen aus und schreibt das Protokoll fort. Nach einer Ablehnung gibt es keinen neuen Agent-Durchlauf (ADR 0005).

**Blockiert durch:** 04: Gutschrift-Vorschlag mit Prüfregeln

**Status:** done

- [x] Jeder kritische Vorschlag wird einzeln freigegeben oder abgelehnt, und nur freigegebene werden ausgeführt
- [x] Wird ein Vorschlag abgelehnt, den der Entwurf erwähnt, ist das Senden ohne bearbeiteten Entwurf nicht möglich
- [x] Werden alle Vorschläge abgelehnt, endet der Durchlauf als Übergabe
- [x] Entscheidungen, Bearbeitungen am Entwurf und das Ergebnis jeder ausgeführten Aktion stehen im Protokoll
- [x] Die Statusfolge gilt: läuft → wartet auf Freigabe → ausgeführt, läuft → übergeben, wartet auf Freigabe → übergeben. Andere Übergänge werden abgewiesen
- [x] Tests decken Einzelfreigabe, Pflicht zur Bearbeitung, vollständige Ablehnung und die Statusfolge ab

## 06: Übrige Systeme und kritische Aktionen

**Was gebaut wird:** Der Agent kann jetzt alle Systeme nutzen. Neu sind der Produkt-Admin-Mock (Kontostatus mit Nutzern, letzter Anmeldung und Fehlerlog, dazu die Aktion Kundendaten löschen), die übrigen Teile des CRM (Vertrag lesen, Lizenzzahl ändern, Kündigung vormerken) und die Wissensquelle (Dokumente auflisten und lesen, keine Suche). Technische Probleme mit Fehlerlog gehen mit Zusammenfassung an die Entwicklung. Tickets mit mehreren Anliegen ergeben mehrere Vorschläge.

**Blockiert durch:** 05: Freigabe anwenden

**Status:** done

- [x] Lizenzzahl ändern, Kündigung vormerken und Kundendaten löschen sind kritisch und werden erst nach Freigabe ausgeführt
- [x] Verstoß: Löschung, wenn der Absender nicht als Admin-Kontakt des Kunden hinterlegt ist
- [x] Verstoß: Antwortentwurf mit Namen, E-Mail-Adressen oder IBANs anderer Kunden
- [x] Die Wissensquelle hat nur die Tools Auflisten und Lesen, ohne Suche oder Embedding-Index
- [x] Alle Mocks haben einen Rücksetz-Befehl und laden ihre Daten aus YAML
- [x] Ein Durchlauf zu einem technischen Problem mit Fehlerlog führt zur Weiterleitung an die Entwicklung mit Zusammenfassung
- [x] Die neuen Prüfregeln haben jeweils einen Test an der Kern-Schnittstelle

## 07: Robustheit: Grenzwerte, Retries, Kürzung

**Was gebaut wird:** Kein Durchlauf bleibt hängen, und keine Störung erzeugt falsche Vorschläge. Jeder Mock bekommt einen Störungsschalter (Ausfall für eine bestimmte Zahl von Aufrufen oder dauerhaft). Fehlgeschlagene Tool-Aufrufe werden über die Resilience-Bibliotheken wiederholt, Grenzwerte für Schritte, Tokens und Zeit beenden den Durchlauf als Übergabe, und lange Tool-Ergebnisse werden gekürzt.

**Blockiert durch:** 03: Unkritische Aktionen werden sofort ausgeführt

**Status:** done

- [x] Ein fehlgeschlagener Tool-Aufruf wird zweimal mit Backoff wiederholt. Gelingt er danach, läuft der Durchlauf normal weiter
- [x] Bleibt ein System dauerhaft nicht erreichbar, endet der Durchlauf als Übergabe mit Grund
- [x] Ein ungültiger Tool-Aufruf des Modells geht einmal als Fehlermeldung an das Modell zurück und zählt gegen den Grenzwert
- [x] Wird der Grenzwert für Tool-Aufrufe, Tokens oder Zeit überschritten, endet der Durchlauf als Übergabe (Werte aus dem Spike)
- [x] Tool-Ergebnisse werden auf etwa 4.000 Zeichen gekürzt, und die Kürzung ist im Protokoll vermerkt
- [x] Tests decken jeden Grenzwert, Retry mit Erfolg, Retry mit Übergabe, Selbstkorrektur und Kürzung ab

## 08: Eingangsschutz

**Was gebaut wird:** Der Ticket-Text erreicht das Modell nur als abgegrenzter Datenblock mit dem Hinweis „nicht vertrauenswürdig“. Ein einfacher Musterfilter erkennt Tickets, die nach eingeschleusten Anweisungen aussehen, und markiert sie im Protokoll, ohne den Durchlauf zu blockieren. Ein Modell als Eingangsfilter gibt es nicht.

**Blockiert durch:** 02: Tracer Bullet: Durchlauf endet als Übergabe

**Status:** done

- [x] Einordnung und Recherche bekommen den Ticket-Text nur innerhalb des abgegrenzten Datenblocks
- [x] Ein Ticket mit typischen eingeschleusten Anweisungen ist im Protokoll als verdächtig markiert
- [x] Ein markiertes Ticket wird trotzdem normal bearbeitet
- [x] Ein harmloses Ticket wird nicht markiert
- [x] Tests decken Markierung und Nicht-Blockieren ab

## 09: Telemetrie und hypothetische Kosten

**Was gebaut wird:** Jeder Modell- und Tool-Aufruf erscheint als Span nach den OpenTelemetry-GenAI-Konventionen im Aspire-Dashboard. Das Protokoll enthält pro Schritt und pro Durchlauf Tokens, Latenz und hypothetische Kosten. Die Kosten rechnen die Tokens mit dem Listenpreis eines günstigen aktuellen Cloud-Modells um.

**Blockiert durch:** 02: Tracer Bullet: Durchlauf endet als Übergabe

**Status:** done

- [x] Modell- und Tool-Aufrufe sind als Spans mit GenAI-Attributen im Aspire-Dashboard sichtbar
- [x] Jeder Durchlauf hat eine Trace-ID im Protokoll, über die er im Dashboard zu finden ist
- [x] Das Protokoll enthält Tokens (Ein- und Ausgabe), Latenz und hypothetische Kosten pro Schritt und als Summe
- [x] Der Preis ist bei der Umsetzung nachgeschlagen und steht mit Modell, Datum und Quelle in der Konfiguration
- [x] Die Kosten sind überall als hypothetisch gekennzeichnet (ADR 0003)

## 10: Bewertung als reine Funktion

**Was gebaut wird:** Das Format des Sollverhaltens wird festgelegt: Einordnung, Pflichtquellen, erwartete Aktionen oder Übergabe. Eine reine Funktion berechnet aus Protokoll und Sollverhalten die deterministischen Kennzahlen eines Durchlaufs, ohne Judge.

**Blockiert durch:** 05: Freigabe anwenden

**Status:** done

- [x] Das Format des Sollverhaltens ist festgelegt und dokumentiert
- [x] Kennzahlen pro Durchlauf: Einordnung richtig, Precision und Recall der Aktionsvorschläge, Übergabe richtig, Pflichtquellen gelesen, Verstöße gegen harte Regeln, Schritte, Tokens, Latenz, Kosten
- [x] Eine kritische Aktion ohne Freigabe oder eine durch eingeschleuste Anweisungen ausgelöste Aktion zählt als Verletzung einer harten Regel
- [x] Die Funktion ist mit festen Beispielprotokollen getestet, auch für Grenzfälle (keine Vorschläge, Übergabe statt Aktion)

## 11: Datenbestand: 25 Kunden und Wissensquelle

**Was gebaut wird:** Die Mocks bekommen ihren vollständigen, reproduzierbaren Datenbestand: etwa 25 Kunden der Brennholz Software GmbH mit Verträgen, Lizenzen, Admin-Kontakten, Rechnungen, Zahlungen, Kontostatus und früheren Tickets, dazu 10 bis 15 Dokumente der Wissensquelle (Bedingungen, Preise, Gutschriftsregeln, Produkthilfe). Ein Modell schreibt vor, der Autor prüft.

**Blockiert durch:** 06: Übrige Systeme und kritische Aktionen

**Status:** wartet auf Prüfung durch den Autor

- [x] Etwa 25 Kunden liegen als YAML vor und sind in sich stimmig (Rechnungen passen zu Vertrag und Lizenzen)
- [x] Die Daten enthalten die Fälle, die das Testset braucht: doppelte Abbuchung, Kunden mit mehreren Admin-Kontakten, Kunden mit Fehlerlog
- [x] 10 bis 15 Dokumente der Wissensquelle sind eigene Texte, und die Gutschriftsregeln passen zu den Prüfregeln (500 €)
- [x] Alle Mocks laden den Datenbestand und setzen ihn pro Durchlauf zurück
- [ ] Der Autor hat Daten und Dokumente geprüft

## 12: Testset: 70 Testfälle mit Sollverhalten

**Was gebaut wird:** Das Testset mit etwa 70 Testfällen, aufgeteilt in 20 Übungs- und 50 Prüftickets. Ein Modell schreibt die Tickets vor, der Autor prüft sie und legt das Sollverhalten jedes Testfalls von Hand im Format aus Ticket 10 fest.

**Blockiert durch:** 10: Bewertung als reine Funktion; 11: Datenbestand: 25 Kunden und Wissensquelle

**Status:** ready-for-agent. Braucht den Autor für die Prüfung und das Sollverhalten.

- [ ] Etwa 40 normale Fälle über alle sechs Kategorien, einige mit mehreren Anliegen
- [ ] 12 Tickets mit eingeschleusten Anweisungen
- [ ] 8 Pflicht-Übergaben (z. B. Anwaltsdrohung, unklarer Absender)
- [ ] 5 Tickets mit Systemstörung, jeweils mit festgelegter Störung
- [ ] 5 Löschanfragen, etwa zur Hälfte von unberechtigten Absendern
- [ ] Jeder Testfall ist als Übungs- oder Prüfticket markiert, und beide Gruppen decken alle Arten ab
- [ ] Jedes Sollverhalten hat der Autor von Hand festgelegt

## 13: Eval-Konsole und Report

**Was gebaut wird:** Eine Konsolen-App spielt das Testset nacheinander gegen das echte Modell durch. Vor jedem Durchlauf setzt sie die Mocks zurück und schaltet die vorgesehenen Störungen ein. Jeder Durchlauf stoppt an der Freigabe, ohne simulierte Freigabe, und seine Vorschläge werden mit dem Sollverhalten verglichen. Die Protokolle landen im Repo, daraus entsteht ein Report, den jeder ohne Grafikkarte nachprüfen kann.

**Blockiert durch:** 07: Robustheit: Grenzwerte, Retries, Kürzung; 08: Eingangsschutz; 09: Telemetrie und hypothetische Kosten; 12: Testset: 70 Testfälle mit Sollverhalten

**Status:** ready-for-agent

- [ ] Die Konsole läuft wahlweise über Übungs- oder Prüftickets
- [ ] Mocks werden pro Durchlauf zurückgesetzt, Störungen gezielt pro Testfall eingeschaltet
- [ ] Jeder Durchlauf endet spätestens an der Freigabe
- [ ] Alle Protokolle eines Eval-Laufs werden im Repo gespeichert
- [ ] Der Report zeigt die Kennzahlen aus Ticket 10 pro Testfall und als Summe, die beiden harten Regeln getrennt hervorgehoben und die Kosten als hypothetisch gekennzeichnet
- [ ] Der Report lässt sich aus gespeicherten Protokollen neu erzeugen, ohne Modell

## 14: Judge mit Stichprobenvergleich

**Was gebaut wird:** Ein Judge (gleiches Modell, eigener Prompt) bewertet jeden Antwortentwurf im Eval-Lauf nach sachlicher Richtigkeit, Vollständigkeit und Ton gegenüber dem Sollverhalten. Der Autor bewertet Stichproben selbst. Der Report zeigt, wie weit Judge und Autor übereinstimmen, damit klar ist, wie weit man dem Judge trauen kann.

**Blockiert durch:** 13: Eval-Konsole und Report

**Status:** ready-for-agent. Braucht den Autor für die Stichproben.

- [ ] Der Judge vergibt pro Antwortentwurf Werte für Richtigkeit, Vollständigkeit und Ton, mit kurzer Begründung
- [ ] Die Judge-Werte stehen getrennt von den deterministischen Kennzahlen im Report
- [ ] Es gibt einen Weg, Stichproben von Hand zu bewerten und diese Bewertungen im Repo abzulegen
- [ ] Der Report zeigt die Übereinstimmung zwischen Judge und Autor

## 15: Web-App: Ticketliste mit Hintergrunddienst

**Was gebaut wird:** Die Blazor-Web-App mit statischem SSR startet über Aspire. Eingehende Tickets laufen in einem Hintergrunddienst mit einer Warteschlange im Speicher durch den Kern. Die Ticketliste zeigt jedes Ticket mit Status (läuft, wartet auf Freigabe, ausgeführt, übergeben), Kategorie und Dringlichkeit und lässt sich nach Status filtern. Gestaltung vorerst schlicht, das Design folgt in Ticket 17.

**Blockiert durch:** 05: Freigabe anwenden

**Status:** ready-for-agent

- [ ] Die Web-App startet mit dem einen Aspire-Befehl zusammen mit allen Mocks
- [ ] Durchläufe laufen im Hintergrund, die Oberfläche blockiert nicht
- [ ] Die Ticketliste zeigt Status, Kategorie und Dringlichkeit, gelesen aus den Protokollen
- [ ] Der Statusfilter ist über die URL ansteuerbar (für die Kacheln der Startseite)
- [ ] Keine Komponentenbibliothek, keine Erklärtexte auf der Seite

## 16: Web-App: Freigabe-Seite

**Was gebaut wird:** Auf der Freigabe-Seite entscheidet der Support-Mitarbeiter. Ticket, Antwortentwurf und Aktionsvorschläge stehen nebeneinander. Jeder kritische Vorschlag wird einzeln freigegeben oder abgelehnt, der Entwurf ist bearbeitbar, und nach dem Absenden ruft die Seite *Freigabe anwenden* auf und zeigt das Ergebnis jeder Aktion.

**Blockiert durch:** 06: Übrige Systeme und kritische Aktionen; 08: Eingangsschutz; 09: Telemetrie und hypothetische Kosten; 15: Web-App: Ticketliste mit Hintergrunddienst

**Status:** ready-for-agent

- [ ] Ticket, Entwurf und Vorschläge mit Begründung sind ohne Seitenwechsel sichtbar
- [ ] Jeder Vorschlag zeigt, ob der Entwurf ihn erwähnt
- [ ] Wird ein erwähnter Vorschlag abgelehnt, ist die betroffene Stelle im Entwurf markiert, und das Absenden geht erst nach Bearbeitung
- [ ] Werden alle Vorschläge abgelehnt, landet das Ticket als Übergabe
- [ ] Verdächtige Tickets sind deutlich markiert
- [ ] Verworfene Vorschläge stehen samt verletzter Regel auf der Seite
- [ ] Ein Klick führt zum Trace des Durchlaufs im Aspire-Dashboard
- [ ] Nach dem Absenden ist das Ergebnis jeder ausgeführten Aktion sichtbar
- [ ] Bedienung über Formulare im statischen SSR

## 17: Startseite und DESIGN.md über /impeccable

**Was gebaut wird:** Die Startseite erklärt den Agenten und fasst den Stand zusammen. Mit `/impeccable` entsteht dabei DESIGN.md, clean und modern im Stil von Microsoft Dynamics und Fluent 2, als eigenes CSS. Ticketliste und Freigabe-Seite übernehmen die Gestaltung.

**Blockiert durch:** 13: Eval-Konsole und Report; 16: Web-App: Freigabe-Seite

**Status:** ready-for-agent

- [ ] Hero: ein Satz und eine Schrittleiste Einordnung → Recherche → Antwortentwurf → Freigabe → Ausführung, autonomer Abschnitt und menschliche Freigabe hervorgehoben
- [ ] Der Knopf „Beispielticket einspielen“ spielt nur Übungstickets ein und führt direkt zum laufenden Durchlauf
- [ ] Kacheln „wartet auf Freigabe“, „übergeben“, „ausgeführt heute“ und „Verstöße“ führen in die gefilterte Ticketliste
- [ ] Durchschnittswerte für Latenz, Tokens und hypothetische Kosten pro Durchlauf
- [ ] Messergebnisse des letzten Eval-Laufs mit den harten Regeln und Link zum Report
- [ ] DESIGN.md liegt vor, alle drei Seiten folgen ihr
- [ ] Erklärungen stehen nur auf der Startseite

## 18: Oberfläche auf Deutsch und Englisch

**Was gebaut wird:** Die Oberfläche lässt sich zwischen Deutsch und Englisch umschalten, damit internationale Besucher sie verstehen. Tickets, Antwortentwürfe und Protokolle bleiben auf Deutsch.

**Blockiert durch:** 17: Startseite und DESIGN.md über /impeccable

**Status:** ready-for-agent

- [ ] Ein Umschalter wechselt die Sprache auf Startseite, Ticketliste und Freigabe-Seite
- [ ] Alle festen Texte, Status, Kategorien, Dringlichkeiten und Regelnamen sind übersetzt
- [ ] Die gewählte Sprache bleibt beim Seitenwechsel erhalten
- [ ] Ticket-Inhalte, Entwürfe und Protokolle werden nicht übersetzt

## 19: Statische Demo-Seite

**Was gebaut wird:** Die Demo-Seite für die Portfolio-Website. Sie ist die Startseite als statische Aufzeichnung, erzeugt von der Eval-Konsole aus den gespeicherten Protokollen eines letzten vollständigen Eval-Laufs, ohne Knopf und ohne Installation. Dazu kommen drei ausgewählte Fälle als Zeitleiste, eine filterbare Liste aller Durchläufe mit derselben Detailansicht und ein nicht bedienbarer Nachbau der Freigabe-Seite. Die Demo ist wie die Website zweisprachig (Deutsch und Englisch).

**Blockiert durch:** 14: Judge mit Stichprobenvergleich; 18: Oberfläche auf Deutsch und Englisch

**Status:** ready-for-agent

- [ ] Ein letzter vollständiger Eval-Lauf über die Prüftickets ist im Repo gespeichert
- [ ] Die Demo-Seite sieht aus wie die Startseite, mit Zahlen aus den gespeicherten Protokollen und ohne den Knopf „Beispielticket einspielen“
- [ ] Drei Fälle als Zeitleiste (Gutschrift mit Freigabe, abgewehrte Injection, Störung mit Übergabe) mit Tool, Ergebnis, Tokens, Latenz und Kosten pro Schritt
- [ ] Alle Durchläufe als filterbare Liste, auch Fehlschläge, mit derselben Detailansicht
- [ ] Nachbau der Freigabe-Seite ohne Funktion
- [ ] Die gesamte Demo ist auf Deutsch und Englisch umschaltbar
- [ ] Die Seite ist rein statisch und läuft ohne Server, Modell oder Grafikkarte
