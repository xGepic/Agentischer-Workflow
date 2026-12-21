# 11: Datenbestand: 25 Kunden und Wissensquelle

**Was gebaut wird:** Die Mocks bekommen ihren vollständigen, reproduzierbaren Datenbestand: etwa 25 Kunden der Brennholz Software GmbH mit Verträgen, Lizenzen, Admin-Kontakten, Rechnungen, Zahlungen, Kontostatus und früheren Tickets, dazu 10 bis 15 Dokumente der Wissensquelle (Bedingungen, Preise, Gutschriftsregeln, Produkthilfe). Ein Modell schreibt vor, der Autor prüft.

**Blockiert durch:** 06: Übrige Systeme und kritische Aktionen

**Status:** ready-for-agent. Braucht den Autor für die Prüfung der Daten und Dokumente.

- [ ] Etwa 25 Kunden liegen als YAML vor und sind in sich stimmig (Rechnungen passen zu Vertrag und Lizenzen)
- [ ] Die Daten enthalten die Fälle, die das Testset braucht: doppelte Abbuchung, Kunden mit mehreren Admin-Kontakten, Kunden mit Fehlerlog
- [ ] 10 bis 15 Dokumente der Wissensquelle sind eigene Texte, und die Gutschriftsregeln passen zu den Prüfregeln (500 €)
- [ ] Alle Mocks laden den Datenbestand und setzen ihn pro Durchlauf zurück
- [ ] Der Autor hat Daten und Dokumente geprüft
