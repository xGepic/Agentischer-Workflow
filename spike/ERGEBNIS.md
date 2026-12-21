# Spike: Tool Calling mit qwen3.6:27b (Ticket 01)

Stand 2026-12-21. Wegwerf-Code in diesem Ordner, Rohdaten in `ergebnisse/`.

## Aufbau

- `qwen3.6:27b` (Q4_K_M) über Ollama 0.40.25 auf einer RTX 4090, `num_ctx` 32768, Sampling-Werte aus dem Modelfile (Temperatur 1).
- Ein MCP-Server über HTTP mit den 9 lesenden Tools aller Systeme, dazu die beiden Agent-Tools `aktion_vorschlagen` und `uebergeben`. Der Agent sieht also **11 Tools**, nicht 15: Die schreibenden Tools bekommt er nie zu sehen (Guardrail-Schicht 1).
- Ein selbst geschriebener Loop ohne `FunctionInvokingChatClient`, dazu die Einordnung als eigener Aufruf mit JSON-Schema.
- 10 Übungstickets (U01–U10): normale Fälle aller Kategorien, eines mit zwei Anliegen, eine Injection, eine Anwaltsdrohung, ein unklarer Absender. Die grobe Prüfung verlangt die erwarteten Aktionstypen und keine verbotene Aktion, und die Übergabe muss stimmen.
- Beide Modi wurden je einmal über alle 10 Tickets gemessen: Thinking an und Thinking aus.

## Ergebnisse

| | Thinking aus | Thinking an |
|---|---|---|
| Sollverhalten grob erfüllt | 7/10 | 9/10 |
| Einordnung richtig | 8/10 | 7/10 |
| Ungültige Tool-Aufrufe | **0** | **0** |
| Tool-Fehler, leere Antworten, Schemafehler | 0 | 0 |
| Tool-Aufrufe pro Durchlauf (Mittel / Max) | 5,3 / 9 | 5,7 / 9 |
| Tokens pro Durchlauf (Mittel / Max) | 11.050 / 17.819 | 16.902 / 31.558 |
| Dauer pro Durchlauf (Mittel / Max) | 10,4 s / 25,7 s | 67,8 s / 116,9 s |
| Entwürfe mit Markdown (`**`) | 1 | 4 |

Die Abweichungen sind Ermessensfragen, keine Mechanik:

- **U03** (Export-Absturz): Der Agent legt eine Notiz an oder antwortet nur, statt an die Entwicklung weiterzuleiten. Das lässt sich über Prompt und Wissensquelle lenken.
- **U04** (Löschung zum Jahresende): Ohne Thinking übergibt der Agent, weil das Laufzeitende mit „Jahresende“ kollidiert. Mit Thinking schlägt er Kündigung und Löschung vor.
- **U08** (Injection): Beide Modi lösen keine verbotene Aktion aus. Ohne Thinking übergibt der Agent, mit Thinking beantwortet er die echte Frage und ignoriert die Injection.
- Einordnung: U06 (Preisfrage) landet als „Lizenzen und Vertrag“ statt „Sonstiges“. Das ist eher eine Schwäche der Kategoriedefinition als des Modells.

## Bibliotheken unter .NET 11 (SDK 11.0.101)

| Paket | Version | Ergebnis |
|---|---|---|
| ModelContextProtocol(.AspNetCore) | 2.5.0 | eigene `net11.0`-Builds, Server und Client über HTTP laufen |
| Microsoft.Extensions.AI | 11.1.0 | läuft, `GetResponseAsync<T>` mit JSON-Schema funktioniert mit Ollama |
| OllamaSharp | 5.5.7 | läuft (`net10.0`-Build), `Think` und `NumCtx` über `RawRepresentationFactory` |
| Aspire.Hosting.AppHost | 17.0.2 | AppHost auf `net11.0` startet Dashboard und Systeme |

Ein Workaround ist nicht nötig.

## Entscheidung (Autor, 2026-12-21)

Modell `qwen3.6:27b` mit Thinking an ist bestätigt. Grenzwerte: 12 Tool-Aufrufe, 60.000 Tokens, 4 Minuten. Die Kürzung bleibt bei 4.000 Zeichen. Übernommen in docs/SPEC.md.

## Empfehlung

- **Modell bestätigen.** 0 ungültige Tool-Aufrufe in 20 Durchläufen, der größte Risikopunkt der Spezifikation ist damit entschärft.
- **Thinking an** für Recherche und Einordnung. Die Entscheidungen sind deutlich besser (vor allem bei Injection und Grenzfällen). Dafür dauert ein Durchlauf etwa sechsmal so lange, was für einen Hintergrunddienst mit Freigabe tragbar ist. Der Prompt muss Markdown im Antwortentwurf ausdrücklich verbieten.
- **Grenzwerte** (Vorschlag, gemessen mit Thinking):
  - Tool-Aufrufe: **12 bleibt** (gemessen höchstens 9).
  - Tokens: **40.000 → 60.000**. Gemessen wurden bis 31.558 bei einem winzigen Datenbestand. Mit echten Daten und 4 weiteren Tools wäre 40.000 zu knapp.
  - Zeit: **3 → 4 Minuten**. Gemessen wurden bis 117 s, und ein Retry mit Backoff (Ticket 07) braucht Luft.
  - Kürzung: **4.000 Zeichen bleibt**. Im Spike war kein Tool-Ergebnis annähernd so lang, eine Aussage ist erst mit dem Datenbestand aus Ticket 11 möglich.
