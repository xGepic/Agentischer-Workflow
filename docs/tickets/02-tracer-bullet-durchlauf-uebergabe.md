# 02: Tracer Bullet: Durchlauf endet als Übergabe

**Was gebaut wird:** Der erste vollständige Weg durch alle Schichten. Ein Befehl startet über Aspire den CRM-Mock als MCP-Server. Der Kern nimmt ein Ticket an und führt *Durchlauf starten* aus: Einordnung nach Kategorie und Dringlichkeit mit strukturierter Ausgabe, dann die Recherche als selbst geschriebener ReAct-Loop, in dem der Agent den Kunden über den Absender findet und mit dem Tool *Übergeben* endet. Das Ergebnis ist ein Protokoll als JSON mit allen Schritten und dem Status „übergeben“. Das Repo wird angelegt (git init, MIT-Lizenz).

**Blockiert durch:** 01: Spike: Tool Calling mit qwen3.6:27b

**Status:** ready-for-agent

- [ ] Das Projekt startet mit einem Befehl über den Aspire AppHost, Ollama wird nur als Adresse übergeben
- [ ] Der CRM-Mock läuft als eigener MCP-Server über HTTP, lädt seine Daten aus YAML und hat einen Rücksetz-Befehl
- [ ] Die Schnittstelle des Kerns nimmt `IChatClient` und MCP-Clients von außen an
- [ ] Die Einordnung liefert eine der sechs Kategorien und eine der drei Dringlichkeiten
- [ ] Der Agent sieht nur lesende Tools und das Tool *Übergeben*
- [ ] Das Protokoll enthält jeden Schritt mit Eingabe, Ergebnis, Tokens (Ein- und Ausgabe), Dauer und Status
- [ ] Ein Test mit Fake-`IChatClient` (Skript aus Antworten und Tool-Aufrufen) und dem echten CRM-Mock im Testprozess läuft mit `dotnet test` ohne Grafikkarte
