# 06: Übrige Systeme und kritische Aktionen

**Was gebaut wird:** Der Agent kann jetzt alle Systeme nutzen. Neu sind der Produkt-Admin-Mock (Kontostatus mit Nutzern, letzter Anmeldung und Fehlerlog, dazu die Aktion Kundendaten löschen), die übrigen Teile des CRM (Vertrag lesen, Lizenzzahl ändern, Kündigung vormerken) und die Wissensquelle (Dokumente auflisten und lesen, keine Suche). Technische Probleme mit Fehlerlog gehen mit Zusammenfassung an die Entwicklung. Tickets mit mehreren Anliegen ergeben mehrere Vorschläge.

**Blockiert durch:** 05: Freigabe anwenden

**Status:** ready-for-agent

- [ ] Lizenzzahl ändern, Kündigung vormerken und Kundendaten löschen sind kritisch und werden erst nach Freigabe ausgeführt
- [ ] Verstoß: Löschung, wenn der Absender nicht als Admin-Kontakt des Kunden hinterlegt ist
- [ ] Verstoß: Antwortentwurf mit Namen, E-Mail-Adressen oder IBANs anderer Kunden
- [ ] Die Wissensquelle hat nur die Tools Auflisten und Lesen, ohne Suche oder Embedding-Index
- [ ] Alle Mocks haben einen Rücksetz-Befehl und laden ihre Daten aus YAML
- [ ] Ein Durchlauf zu einem technischen Problem mit Fehlerlog führt zur Weiterleitung an die Entwicklung mit Zusammenfassung
- [ ] Die neuen Prüfregeln haben jeweils einen Test an der Kern-Schnittstelle
