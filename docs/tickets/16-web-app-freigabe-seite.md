# 16: Web-App: Freigabe-Seite

**Was gebaut wird:** Auf der Freigabe-Seite entscheidet der Support-Mitarbeiter. Ticket, Antwortentwurf und Aktionsvorschläge stehen nebeneinander. Jeder kritische Vorschlag wird einzeln freigegeben oder abgelehnt, der Entwurf ist bearbeitbar, und nach dem Absenden ruft die Seite *Freigabe anwenden* auf und zeigt das Ergebnis jeder Aktion.

**Blockiert durch:** 06: Übrige Systeme und kritische Aktionen; 08: Eingangsschutz; 09: Telemetrie und hypothetische Kosten; 15: Web-App: Ticketliste mit Hintergrunddienst

**Status:** ready-for-agent

- [ ] Ticket, Entwurf und Vorschläge mit Begründung sind ohne Seitenwechsel sichtbar
- [ ] Jeder Vorschlag zeigt, ob der Entwurf ihn erwähnt
- [ ] Wird ein erwähnter Vorschlag abgelehnt, ist die betroffene Stelle im Entwurf markiert, und das Absenden geht erst nach Bearbeitung
- [ ] Werden alle Vorschläge abgelehnt, landet das Ticket als Übergabe
- [ ] Verdächtige Tickets sind deutlich markiert
- [ ] Verworfene Vorschläge stehen samt verletzter Regel auf der Seite
- [ ] Ein Klick führt zum Trace des Durchlaufs im Aspire-Dashboard
- [ ] Nach dem Absenden ist das Ergebnis jeder ausgeführten Aktion sichtbar
- [ ] Bedienung über Formulare im statischen SSR
