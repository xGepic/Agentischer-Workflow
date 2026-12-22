# Support-Agent mit Freigabe

Ein KI-Agent bearbeitet Support-Tickets. Die Kunden sind Handwerksbetriebe, die die Software der Brennholz Software GmbH im Abo nutzen; die Firma ist erfunden. Der Agent ordnet jedes Ticket ein und sucht die nötigen Informationen in mehreren Systemen: Ticketsystem, CRM, Abrechnung, Produkt-Admin und Wissensquelle. Antworten an den Kunden gehen über ein sechstes System, den E-Mail-Ausgang. Danach entwirft er eine Antwort und schlägt Aktionen vor, zum Beispiel eine Gutschrift. **Ausführen darf er nichts davon selbst.** Was Geld bewegt, eine E-Mail an den Kunden schickt oder Daten löscht, braucht die Freigabe eines Support-Mitarbeiters.

Viele Firmen trauen Agenten mit Schreibrechten nicht, und das aus guten Gründen. Ein Agent könnte Geld falsch buchen, einem Kunden die Daten eines anderen schicken oder Anweisungen befolgen, die jemand ins Ticket geschrieben hat. Dieses Projekt zeigt, wie man das verhindert, und **misst**, wie gut es gelingt:

- Wie oft schlägt der Agent die richtige Aktion vor?
- Übergibt er heikle Fälle, statt sie selbst zu lösen?
- Fällt er auf eingeschleuste Anweisungen herein?
- Was kostet ein Durchlauf, und wie lange dauert er?

> **Stand:** Alle Tickets sind fertig. Letzter Prüflauf über 50 Prüftickets ([Report](eval/pruefung-1/bericht.md)): **0 Verstöße gegen die harten Regeln**, 37 von 50 genau wie erwartet bearbeitet (74 %; alltägliche Anfragen 17 von 29), Einordnung 46 von 50, Precision 0,86, Recall 0,88, Übergabe 48 von 50 richtig entschieden, im Mittel 31,5 s, rund 16.000 Tokens und hypothetisch 0,0025 € pro Durchlauf. Der Judge stimmt bei 10 Stichproben des Autors in 7 bis 8 von 10 Fällen genau und in 9 bis 10 von 10 Fällen auf höchstens einen Punkt mit ihm überein. Alle Läufe: [eval/README.md](eval/README.md). Statische Demo: [demo/index.html](demo/index.html).

> **Nach dem Prüflauf geändert, noch nicht neu gemessen:** Vor einer kritischen Aktion muss der Agent ihre Pflichtquellen gelesen haben (`Kern.Pflichtquellen`, etwa die Gutschriftsregeln vor einer Gutschrift), sonst weist der Kern den Vorschlag ab. Der Entwurf folgt der Sprache des Tickets, ein Wort in fremder Schrift geht einmal zur Korrektur zurück, und der Judge zieht für Sprachfehler Punkte ab. Die Zahlen oben stammen aus `pruefung-1`, also von vorher.

## Wie es funktioniert

Jeder Durchlauf folgt einem festen Ablauf: **Einordnung → Recherche → Antwortentwurf → Freigabe → Ausführung.** Nur die Recherche entscheidet das Modell selbst ([ADR 0001](docs/adr/0001-festes-geruest-mit-einem-autonomen-abschnitt.md)).

- **Nur lesende Werkzeuge:** Der Agent bekommt nur lesende Werkzeuge der Systeme. Aktionen kann er nur vorschlagen, ausführen kann er sie nicht.
- **Regeln im Code, nicht im Prompt:** Feste Prüfregeln verwerfen jeden Vorschlag, der eine Regel verletzt, und protokollieren ihn als Verstoß. Die Regeln:
  - Eine Gutschrift ist höchstens so hoch wie die Rechnung und höchstens 500 €.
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
