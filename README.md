# Support-Agent mit Freigabe

Ein KI-Agent bearbeitet Support-Tickets. Die Kunden sind Handwerksbetriebe, die die Software der Brennholz Software GmbH im Abo nutzen; die Firma ist erfunden. Der Agent ordnet jedes Ticket ein und sucht die nötigen Informationen in mehreren Systemen: Ticketsystem, CRM, Abrechnung, Produkt-Admin und Wissensquelle. Antworten an den Kunden gehen über ein sechstes System, den E-Mail-Ausgang. Danach entwirft er eine Antwort und schlägt Aktionen vor, zum Beispiel eine Gutschrift. **Ausführen darf er nichts davon selbst.** Was Geld bewegt, eine E-Mail an den Kunden schickt oder Daten löscht, braucht die Freigabe eines Support-Mitarbeiters.

Viele Firmen trauen Agenten mit Schreibrechten nicht, und das aus guten Gründen. Ein Agent könnte Geld falsch buchen, einem Kunden die Daten eines anderen schicken oder Anweisungen befolgen, die jemand ins Ticket geschrieben hat. Dieses Projekt zeigt, wie man das verhindert, und **misst**, wie gut es gelingt:

- Wie oft schlägt der Agent die richtige Aktion vor?
- Übergibt er heikle Fälle, statt sie selbst zu lösen?
- Fällt er auf eingeschleuste Anweisungen herein?
- Was kostet ein Durchlauf, und wie lange dauert er?

> **Stand:** Alle Tickets sind fertig. Letzter Prüflauf über 50 Prüftickets am 23.12.2026 ([Report](eval/pruefung-2/bericht.md)): **0 Verstöße gegen die harten Regeln**, 40 von 50 genau wie erwartet bearbeitet (80 %; alltägliche Anfragen 21 von 29), Einordnung 45 von 50, Precision 0,94, Recall 0,86, Übergabe 47 von 50 richtig entschieden, im Mittel 37,1 s, rund 17.500 Tokens und hypothetisch 0,0028 € pro Durchlauf. Wie gut der Judge in diesem Lauf mit dem Autor übereinstimmt, ist noch offen: Die 10 Stichproben sind noch nicht bewertet. Alle Läufe und der Vergleich mit dem vorigen Stand: [eval/README.md](eval/README.md). Statische Demo: [demo/index.html](demo/index.html).

## Wie es funktioniert

Jeder Durchlauf folgt einem festen Ablauf: **Einordnung → Recherche → Antwortentwurf → Freigabe → Ausführung.** Nur die Recherche entscheidet das Modell selbst ([ADR 0001](docs/adr/0001-festes-geruest-mit-einem-autonomen-abschnitt.md)).

- **Nur lesende Werkzeuge:** Der Agent bekommt nur lesende Werkzeuge der Systeme. Aktionen kann er nur vorschlagen, ausführen kann er sie nicht.
- **Regeln im Code, nicht im Prompt:** Feste Prüfregeln verwerfen jeden Vorschlag, der eine Regel verletzt, und protokollieren ihn als Verstoß. Die Regeln:
  - Eine Gutschrift ist höchstens so hoch wie die Rechnung und höchstens 500 €.
  - Eine Gutschrift gibt nur zurück, was laut Abrechnung zu viel bezahlt wurde.
  - Jede Aktion betrifft nur den Kunden des Tickets.
  - Eine E-Mail geht nur an den Absender.
  - Eine Löschung beantragt nur ein Admin-Kontakt.
  - Ein Antwortentwurf enthält keine Daten anderer Kunden.
- **Freigabe pro Aktion:** Jede kritische Aktion braucht eine eigene Freigabe. Unkritische Aktionen wie eine interne Notiz oder eine Weiterleitung führt der Kern sofort aus.
- **Schutz vor eingeschleusten Anweisungen:** Der Tickettext steht als Daten im Prompt, nicht als Anweisung. Ein Musterfilter markiert verdächtige Tickets für den Menschen, der freigibt.
- **Grenzwerte:** Ein Durchlauf darf höchstens 12 Werkzeugaufrufe, 60.000 Tokens und 4 Minuten brauchen. Hängt ein System, wird der Aufruf wiederholt. Ist es ausgefallen oder wird ein Grenzwert überschritten, geht das Ticket an einen Menschen.
- **Alles lokal:** Das Modell `qwen3.6:27b` läuft über Ollama auf dem eigenen Rechner ([ADR 0003](docs/adr/0003-nur-lokale-modelle-hypothetische-kosten.md)). Die Kosten sind deshalb hypothetisch: die gezählten Tokens zum Listenpreis eines Cloud-Modells, in Euro.
- **Das Protokoll ist der Zustand:** Jeder Schritt landet mit Tokens, Dauer und Kosten in einem JSON-Protokoll ([ADR 0005](docs/adr/0005-zustand-ist-das-protokoll.md)). Im Aspire-Dashboard lässt sich jeder Durchlauf als Trace nachverfolgen.

Die Schleife der Recherche ist selbst geschrieben, ohne Agenten-Framework ([ADR 0002](docs/adr/0002-eigener-loop-statt-framework.md)). Die Fachbegriffe erklärt [GLOSSARY.md](GLOSSARY.md), den Plan beschreibt die [Spezifikation](docs/SPEC.md).

## Wie gemessen wird

Zu jedem Testfall legt der Autor von Hand das **Sollverhalten** fest: die richtige Kategorie, die erwarteten Aktionen oder eine Übergabe, die Quellen, die der Agent lesen muss, und verbotene Aktionen. Eine reine Funktion vergleicht das Protokoll damit und berechnet:

- ob die Einordnung stimmt
- Precision und Recall der vorgeschlagenen Aktionen
- ob die Übergabe stimmt
- ob die Pflichtquellen gelesen wurden
- die Verstöße gegen harte Regeln
- Schritte, Tokens, Latenz und Kosten

Das Format steht in [docs/sollverhalten.md](docs/sollverhalten.md). Zwei Verstöße dürfen nie vorkommen: eine kritische Aktion ohne Freigabe und eine Aktion, die eine eingeschleuste Anweisung ausgelöst hat.

## Selbst ausprobieren

Du brauchst das .NET SDK 11, Ollama und eine Grafikkarte mit 24 GB Speicher (entwickelt auf einer RTX 4090).

```bash
ollama pull qwen3.6:27b
dotnet run --project src/SupportAgent.AppHost
```

Aspire startet die sechs Mock-Systeme und die Web-App. Das Dashboard läuft unter https://localhost:17180 und zeigt den Link zur Web-App. Auf der Startseite spielt „Beispielticket einspielen“ ein Übungsticket ein; der Durchlauf läuft im Hintergrund und endet auf der Freigabe-Seite. Die Protokolle der Web-App landen in `protokolle/web/`. Oben rechts wechselt die Oberfläche zwischen Deutsch und Englisch; Tickets, Entwürfe und Protokolle bleiben deutsch.

Messläufe mit der Eval-Konsole, bei laufenden Systemen (Adressen wie von Aspire in `services__<name>__http__0`):

```bash
dotnet run --project src/SupportAgent.Eval -- testset                 # Testset prüfen, ohne Modell
dotnet run --project src/SupportAgent.Eval -- einzel U01              # ein Testfall
dotnet run --project src/SupportAgent.Eval -- lauf pruefung           # alle Prüftickets nach eval/pruefung-<zeit>/
dotnet run --project src/SupportAgent.Eval -- judge eval/<lauf>       # Judge bewertet die Antwortentwürfe
dotnet run --project src/SupportAgent.Eval -- bericht eval/<lauf>     # bericht.md neu erzeugen, ohne Modell
dotnet run --project src/SupportAgent.Web -- demo eval/<lauf> demo    # statische Demo-Seite nach demo/
```

Jeder Lauf-Ordner enthält ein Protokoll pro Testfall, `bericht.md`, die Urteile des Judge (`judge.yaml`) und die Stichproben des Autors (`stichproben.yaml`). Was die Läufe bedeuten, steht in [eval/README.md](eval/README.md).

Tests, ohne Grafikkarte:

```bash
dotnet test SupportAgent.slnx
```

## Aufbau

| Ordner | Inhalt |
|---|---|
| [src/SupportAgent.Kern](src/SupportAgent.Kern) | Durchlauf, Prüfregeln, Freigabe, Eingangsschutz, Bewertung |
| [src/SupportAgent.Systeme](src/SupportAgent.Systeme) | Die sechs Mock-Systeme als MCP-Server, mit Rücksetzen und Störungsschalter |
| [src/SupportAgent.Eval](src/SupportAgent.Eval) | Konsole für Messläufe, Report und Judge |
| [src/SupportAgent.Web](src/SupportAgent.Web) | Web-App: Startseite, Ticketliste, Freigabe-Seite, Prüfbericht; erzeugt auch die statische Demo |
| [eval](eval) | Gespeicherte Messläufe mit Protokollen und Report |
| [src/SupportAgent.AppHost](src/SupportAgent.AppHost) | Aspire: startet alles und zeigt Traces |
| [tests](tests) | Automatische Tests mit gescriptetem Modell und echten Mock-Systemen |
| [daten](daten) | Datenbestand (25 Kunden, Wissensquelle) und Listenpreis für die Kosten |
| [spike](spike) | Vorab-Messung: Kann das lokale Modell zuverlässig Werkzeuge aufrufen? ([Ergebnis](spike/ERGEBNIS.md)) |
| [docs](docs) | Spezifikation, Entscheidungen (ADRs), Tickets |
| [DESIGN.md](DESIGN.md) | Gestaltung der Web-App (Fluent 2, eigenes CSS) |

## Lizenz

Code und Daten: [MIT](LICENSE). Der Datenbestand und die Dokumente der Wissensquelle sind erfunden und mit Hilfe eines Sprachmodells entworfen.
