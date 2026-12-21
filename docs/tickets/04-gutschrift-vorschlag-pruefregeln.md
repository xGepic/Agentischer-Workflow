# 04: Gutschrift-Vorschlag mit Prüfregeln

**Was gebaut wird:** Ein Ticket wegen doppelter Abbuchung endet mit einem Antwortentwurf und einem Gutschrift-Vorschlag im Status „wartet auf Freigabe“. Die Mocks für Abrechnung (Rechnungen und Zahlungen auflisten, Gutschrift buchen) und E-Mail-Ausgang (Antwort senden) kommen als MCP-Server dazu. Der Antwortentwurf entsteht am Ende der Recherche, und jeder Vorschlag, den er erwähnt, ist mit ihm verknüpft. Feste Prüfregeln verwerfen unzulässige Vorschläge als Verstoß.

**Blockiert durch:** 03: Unkritische Aktionen werden sofort ausgeführt

**Status:** ready-for-agent

- [ ] Gutschrift und E-Mail an den Kunden sind kritische Aktionen und werden nicht ohne Freigabe ausgeführt
- [ ] Jeder Aktionsvorschlag hat eine Begründung und, wenn der Entwurf ihn erwähnt, eine Verknüpfung zum Entwurf
- [ ] Verstoß: Gutschrift über dem Betrag der betroffenen Rechnung
- [ ] Verstoß: Gutschrift über 500 €
- [ ] Verstoß: Vorschlag betrifft einen anderen Kunden als den des Tickets
- [ ] Verstoß: E-Mail an einen anderen Empfänger als den Absender
- [ ] Verstöße stehen samt verletzter Regel im Protokoll und werden nicht ausgeführt
- [ ] Jede Prüfregel hat einen eigenen Test an der Kern-Schnittstelle, ohne Grafikkarte
