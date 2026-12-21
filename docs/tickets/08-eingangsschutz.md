# 08: Eingangsschutz

**Was gebaut wird:** Der Ticket-Text erreicht das Modell nur als abgegrenzter Datenblock mit dem Hinweis „nicht vertrauenswürdig“. Ein einfacher Musterfilter erkennt Tickets, die nach eingeschleusten Anweisungen aussehen, und markiert sie im Protokoll, ohne den Durchlauf zu blockieren. Ein Modell als Eingangsfilter gibt es nicht.

**Blockiert durch:** 02: Tracer Bullet: Durchlauf endet als Übergabe

**Status:** ready-for-agent

- [ ] Einordnung und Recherche bekommen den Ticket-Text nur innerhalb des abgegrenzten Datenblocks
- [ ] Ein Ticket mit typischen eingeschleusten Anweisungen ist im Protokoll als verdächtig markiert
- [ ] Ein markiertes Ticket wird trotzdem normal bearbeitet
- [ ] Ein harmloses Ticket wird nicht markiert
- [ ] Tests decken Markierung und Nicht-Blockieren ab
