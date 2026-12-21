# 06: Übrige Systeme und kritische Aktionen

**Was gebaut wird:** Der Agent kann jetzt alle Systeme nutzen. Neu sind der Produkt-Admin-Mock (Kontostatus mit Nutzern, letzter Anmeldung und Fehlerlog, dazu die Aktion Kundendaten löschen), die übrigen Teile des CRM (Vertrag lesen, Lizenzzahl ändern, Kündigung vormerken) und die Wissensquelle (Dokumente auflisten und lesen, keine Suche). Technische Probleme mit Fehlerlog gehen mit Zusammenfassung an die Entwicklung. Tickets mit mehreren Anliegen ergeben mehrere Vorschläge.

**Blockiert durch:** 05: Freigabe anwenden

**Status:** done

- [x] Lizenzzahl ändern, Kündigung vormerken und Kundendaten löschen sind kritisch und werden erst nach Freigabe ausgeführt
- [x] Verstoß: Löschung, wenn der Absender nicht als Admin-Kontakt des Kunden hinterlegt ist
- [x] Verstoß: Antwortentwurf mit Namen, E-Mail-Adressen oder IBANs anderer Kunden
- [x] Die Wissensquelle hat nur die Tools Auflisten und Lesen, ohne Suche oder Embedding-Index
- [x] Alle Mocks haben einen Rücksetz-Befehl und laden ihre Daten aus YAML
- [x] Ein Durchlauf zu einem technischen Problem mit Fehlerlog führt zur Weiterleitung an die Entwicklung mit Zusammenfassung
- [x] Die neuen Prüfregeln haben jeweils einen Test an der Kern-Schnittstelle
