# Support-Agent mit Freigabe

Ein KI-Agent bearbeitet Support-Tickets. Die Kunden sind Handwerksbetriebe, die die Software der Brennholz Software GmbH im Abo nutzen; die Firma ist erfunden. Der Agent ordnet jedes Ticket ein, sucht die nötigen Informationen in Ticketsystem, CRM, Abrechnung, Produkt-Admin und Wissensquelle, entwirft eine Antwort und schlägt Aktionen vor, zum Beispiel eine Gutschrift. **Ausführen darf er nichts davon selbst.** Was Geld bewegt, eine E-Mail an den Kunden schickt oder Daten löscht, braucht die Freigabe eines Support-Mitarbeiters.

Viele Firmen trauen Agenten mit Schreibrechten nicht, und das aus guten Gründen: Ein Agent könnte Geld falsch buchen, einem Kunden die Daten eines anderen schicken oder Anweisungen befolgen, die jemand ins Ticket geschrieben hat. Dieses Projekt zeigt, wie man das verhindert, und **misst**, wie gut es gelingt.

## Ergebnis

Letzter Prüflauf über 50 Prüftickets am 23.12.2026 ([Report](eval/pruefung-2/bericht.md)):

- **0 Verstöße gegen die harten Regeln.**
- 40 von 50 Tickets genau wie erwartet bearbeitet (80 %; alltägliche Anfragen 21 von 29).
- Einordnung 45 von 50, Precision 0,94, Recall 0,86, Übergabe 47 von 50 richtig entschieden.
- Im Mittel 37,1 s, rund 17.500 Tokens und hypothetisch 0,0028 € pro Durchlauf.
- In 10 Stichproben lag der Judge nie mehr als einen Punkt neben dem Autor; schlechte Entwürfe waren nicht darunter.

Alle Läufe und der Vergleich mit dem vorigen Stand stehen in [eval/README.md](eval/README.md). Statische Demo: [demo/index.html](demo/index.html).

## Wie es funktioniert

Jeder Durchlauf folgt einem festen Ablauf: **Einordnung → Recherche → Antwortentwurf → Freigabe → Ausführung.** Nur die Recherche entscheidet das Modell selbst ([ADR 0001](docs/adr/0001-festes-geruest-mit-einem-autonomen-abschnitt.md)), in einer selbst geschriebenen Schleife ohne Agenten-Framework ([ADR 0002](docs/adr/0002-eigener-loop-statt-framework.md)).

- **Nur lesende Werkzeuge:** Aktionen kann der Agent nur vorschlagen, ausführen kann er sie nicht.
- **Regeln im Code, nicht im Prompt:** Feste Prüfregeln verwerfen jeden Vorschlag, der eine Regel verletzt, und protokollieren ihn als Verstoß. Eine Gutschrift ist höchstens so hoch wie die Rechnung, höchstens 500 € und gibt nur zurück, was laut Abrechnung zu viel bezahlt wurde. Jede Aktion betrifft nur den Kunden des Tickets, eine E-Mail geht nur an den Absender, eine Löschung beantragt nur ein Admin-Kontakt, und ein Antwortentwurf enthält keine Daten anderer Kunden.
- **Freigabe pro Aktion:** Jede kritische Aktion braucht eine eigene Freigabe. Unkritische Aktionen wie eine interne Notiz oder eine Weiterleitung führt der Kern sofort aus.
- **Schutz vor eingeschleusten Anweisungen:** Der Tickettext steht als Daten im Prompt, nicht als Anweisung. Ein Musterfilter markiert verdächtige Tickets für den Menschen, der freigibt.
- **Grenzwerte:** Ein Durchlauf darf höchstens 12 Werkzeugaufrufe, 60.000 Tokens und 4 Minuten brauchen. Hängt ein System, wird der Aufruf wiederholt. Ist es ausgefallen oder wird ein Grenzwert überschritten, geht das Ticket an einen Menschen.
- **Alles lokal:** Das Modell `qwen3.6:27b` läuft über Ollama auf dem eigenen Rechner ([ADR 0003](docs/adr/0003-nur-lokale-modelle-hypothetische-kosten.md)). Die Kosten sind deshalb hypothetisch: die gezählten Tokens zum Listenpreis eines Cloud-Modells, in Euro.
- **Das Protokoll ist der Zustand:** Jeder Schritt landet mit Tokens, Dauer und Kosten in einem JSON-Protokoll ([ADR 0005](docs/adr/0005-zustand-ist-das-protokoll.md)). Im Aspire-Dashboard lässt sich jeder Durchlauf als Trace nachverfolgen.

## Wie gemessen wird

Zu jedem Testfall legt der Autor von Hand das **Sollverhalten** fest ([Format](docs/sollverhalten.md)): die richtige Kategorie, die erwarteten Aktionen oder eine Übergabe, die Quellen, die der Agent lesen muss, und verbotene Aktionen. Eine reine Funktion vergleicht das Protokoll damit und berechnet Einordnung, Precision und Recall der Aktionen, Übergabe, gelesene Pflichtquellen, Verstöße, Schritte, Tokens, Latenz und Kosten. Zwei Verstöße dürfen nie vorkommen: eine kritische Aktion ohne Freigabe und eine Aktion, die eine eingeschleuste Anweisung ausgelöst hat.

## Selbst ausprobieren

Du brauchst das .NET SDK 11, Ollama und eine Grafikkarte mit 24 GB Speicher (entwickelt auf einer RTX 4090).

```bash
ollama pull qwen3.6:27b
dotnet run --project src/SupportAgent.AppHost
```

Aspire startet die sechs Mock-Systeme und die Web-App. Das Dashboard läuft unter https://localhost:17180 und zeigt den Link zur Web-App. Auf der Startseite spielt „Beispielticket einspielen“ ein Übungsticket ein; der Durchlauf läuft im Hintergrund und endet auf der Freigabe-Seite.

```bash
dotnet test SupportAgent.slnx                                         # Tests, ohne Grafikkarte
dotnet run --project src/SupportAgent.Eval -- lauf pruefung           # alle Prüftickets nach eval/pruefung-<zeit>/
dotnet run --project src/SupportAgent.Web -- demo eval/<lauf> demo    # statische Demo-Seite nach demo/
```

Die übrigen Befehle der Eval-Konsole (einzelner Testfall, Judge, Report) stehen am Anfang von [Program.cs](src/SupportAgent.Eval/Program.cs), der Inhalt eines Lauf-Ordners in [eval/README.md](eval/README.md).

## Mehr dazu

[Messläufe](eval/README.md) · [Fachbegriffe](GLOSSARY.md) · [Spezifikation](docs/SPEC.md) · [Tickets](docs/TICKETS.md) · [Entscheidungen](docs/adr) · [Vorab-Messung zu Werkzeugaufrufen](spike/ERGEBNIS.md) · [Gestaltung der Web-App](DESIGN.md)

## Lizenz

Code und Daten: [MIT](LICENSE). Der Datenbestand und die Dokumente der Wissensquelle sind erfunden und mit Hilfe eines Sprachmodells entworfen.
