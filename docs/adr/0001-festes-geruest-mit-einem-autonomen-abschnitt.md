# Festes Gerüst mit genau einem autonomen Abschnitt

Ein Durchlauf folgt festen Schritten: Einordnung, Recherche, Antwortentwurf, Freigabe, Ausführung. Nur die Recherche ist ein Agent-Loop (ReAct), denn nur dort hängt die Reihenfolge der Systemabfragen vom Inhalt des Tickets ab. Einordnung, Freigabe und Ausführung sind deterministischer Code. Damit ist jeder Schritt einzeln messbar, und die Sicherheitsgrenzen hängen nicht davon ab, dass das Modell sich richtig verhält.

## Considered Options

- **Ein Agent steuert alles:** flexibler, aber Freigabe und Grenzen müssten im Prompt stehen statt im Code.
- **Plan-and-Execute:** verworfen. Die nächsten Schritte der Recherche ergeben sich erst aus den Ergebnissen der vorigen (erst nach den Zahlungen ist klar, ob die Rechnungen gebraucht werden). Ein vorab erstellter Plan wäre meist falsch.
- **Mehrere spezialisierte Agenten:** verworfen. Bei rund 15 Tools bringen zusätzliche Agenten nur Übergaben zwischen den Agenten und neue Fehlerquellen, aber keine bessere Lösung.
