# 01: Spike: Tool Calling mit qwen3.6:27b

**Was gebaut wird:** Ein Wegwerf-Prototyp klärt das größte Risiko des Projekts: Kann `qwen3.6:27b` über Ollama mit rund 15 Tools zuverlässig Tool Calling? Mit etwa 10 Übungstickets und minimalen Mock-Daten ruft ein einfacher, selbst geschriebener Loop die Tools auf. Am Ende steht fest, ob das Modell bleibt oder vor allem anderen gewechselt wird. Der Spike prüft außerdem, ob `ModelContextProtocol`, `Microsoft.Extensions.AI` und OllamaSharp .NET 11 unterstützen.

**Blockiert durch:** Keine (kann sofort beginnen)

**Status:** ready-for-agent. Braucht den Autor mit Grafikkarte für die Läufe und die Entscheidung über das Modell.

- [ ] Etwa 10 Übungstickets laufen gegen das echte Modell mit rund 15 Tool-Definitionen
- [ ] Für jedes Ticket ist festgehalten: gültige Tool-Aufrufe, ungültige Aufrufe, Zahl der Schritte, Tokens, Dauer
- [ ] Es ist geklärt und notiert, ob die drei Bibliotheken mit .NET 11 laufen (oder welche Version bzw. welcher Workaround nötig ist)
- [ ] Die Entscheidung über das Modell steht mit Begründung fest (bestätigt oder Ersatz)
- [ ] Die Startwerte der Grenzwerte (12 Tool-Aufrufe, 40.000 Tokens, 3 Minuten, 4.000 Zeichen) sind anhand der Messungen geprüft und in der Spezifikation angepasst
