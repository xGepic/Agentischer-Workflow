# 05: Freigabe anwenden

**Was gebaut wird:** Der Kern bekommt *Freigabe anwenden*: Er nimmt ein Protokoll im Status „wartet auf Freigabe“ und die Entscheidungen des Support-Mitarbeiters (pro Vorschlag freigegeben oder abgelehnt, gegebenenfalls ein bearbeiteter Entwurf), führt die freigegebenen Aktionen aus und schreibt das Protokoll fort. Nach einer Ablehnung gibt es keinen neuen Agent-Durchlauf (ADR 0005).

**Blockiert durch:** 04: Gutschrift-Vorschlag mit Prüfregeln

**Status:** done

- [x] Jeder kritische Vorschlag wird einzeln freigegeben oder abgelehnt, und nur freigegebene werden ausgeführt
- [x] Wird ein Vorschlag abgelehnt, den der Entwurf erwähnt, ist das Senden ohne bearbeiteten Entwurf nicht möglich
- [x] Werden alle Vorschläge abgelehnt, endet der Durchlauf als Übergabe
- [x] Entscheidungen, Bearbeitungen am Entwurf und das Ergebnis jeder ausgeführten Aktion stehen im Protokoll
- [x] Die Statusfolge gilt: läuft → wartet auf Freigabe → ausgeführt, läuft → übergeben, wartet auf Freigabe → übergeben. Andere Übergänge werden abgewiesen
- [x] Tests decken Einzelfreigabe, Pflicht zur Bearbeitung, vollständige Ablehnung und die Statusfolge ab
