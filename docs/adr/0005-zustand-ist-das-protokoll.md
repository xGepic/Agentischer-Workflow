# Der Zustand eines Durchlaufs ist sein Protokoll, kein Checkpointing

Die Freigabe kommt nach der Recherche (ADR 0001). Ein unterbrochener Durchlauf muss deshalb nie den Agent-Loop fortsetzen, sondern nur noch die freigegebenen Aktionen deterministisch ausführen. Der gesamte Zustand ist das Protokoll des Durchlaufs, eine JSON-Datei mit allen Schritten und dem Status (läuft, wartet auf Freigabe, ausgeführt, übergeben). Gesprächsverläufe werden nicht gespeichert oder wiederhergestellt, und es gibt keine Datenbank. Tool-Ergebnisse werden auf etwa 4.000 Zeichen gekürzt, den Rest begrenzen die Grenzwerte für Schritte und Tokens.

## Consequences

Soll der Agent später nach der Freigabe weiterarbeiten (z. B. auf eine Rückfrage des Kunden reagieren), braucht es echtes Checkpointing. Dann muss diese Entscheidung neu getroffen werden.
