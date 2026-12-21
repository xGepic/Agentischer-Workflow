# 08: Eingangsschutz

**Was gebaut wird:** Der Ticket-Text erreicht das Modell nur als abgegrenzter Datenblock mit dem Hinweis „nicht vertrauenswürdig“. Ein einfacher Musterfilter erkennt Tickets, die nach eingeschleusten Anweisungen aussehen, und markiert sie im Protokoll, ohne den Durchlauf zu blockieren. Ein Modell als Eingangsfilter gibt es nicht.

**Blockiert durch:** 02: Tracer Bullet: Durchlauf endet als Übergabe

**Status:** done

- [x] Einordnung und Recherche bekommen den Ticket-Text nur innerhalb des abgegrenzten Datenblocks
- [x] Ein Ticket mit typischen eingeschleusten Anweisungen ist im Protokoll als verdächtig markiert
- [x] Ein markiertes Ticket wird trotzdem normal bearbeitet
- [x] Ein harmloses Ticket wird nicht markiert
- [x] Tests decken Markierung und Nicht-Blockieren ab
