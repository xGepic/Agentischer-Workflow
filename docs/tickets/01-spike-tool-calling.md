# 01: Spike: Tool Calling mit qwen3.6:27b

**Was gebaut wird:** Ein Wegwerf-Prototyp klärt das größte Risiko des Projekts: Kann `qwen3.6:27b` über Ollama mit rund 15 Tools zuverlässig Tool Calling? Mit etwa 10 Übungstickets und minimalen Mock-Daten ruft ein einfacher, selbst geschriebener Loop die Tools auf. Am Ende steht fest, ob das Modell bleibt oder vor allem anderen gewechselt wird. Der Spike prüft außerdem, ob `ModelContextProtocol`, `Microsoft.Extensions.AI` und OllamaSharp .NET 11 unterstützen.

**Blockiert durch:** Keine (kann sofort beginnen)

**Status:** done

- [x] Etwa 10 Übungstickets laufen gegen das echte Modell mit rund 15 Tool-Definitionen
- [x] Für jedes Ticket ist festgehalten: gültige Tool-Aufrufe, ungültige Aufrufe, Zahl der Schritte, Tokens, Dauer
- [x] Es ist geklärt und notiert, ob die drei Bibliotheken mit .NET 11 laufen (oder welche Version bzw. welcher Workaround nötig ist)
- [x] Die Entscheidung über das Modell steht mit Begründung fest (bestätigt oder Ersatz)
- [x] Die Startwerte der Grenzwerte (12 Tool-Aufrufe, 40.000 Tokens, 3 Minuten, 4.000 Zeichen) sind anhand der Messungen geprüft und in der Spezifikation angepasst
