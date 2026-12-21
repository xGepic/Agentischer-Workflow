# 15: Web-App: Ticketliste mit Hintergrunddienst

**Was gebaut wird:** Die Blazor-Web-App mit statischem SSR startet über Aspire. Eingehende Tickets laufen in einem Hintergrunddienst mit einer Warteschlange im Speicher durch den Kern. Die Ticketliste zeigt jedes Ticket mit Status (läuft, wartet auf Freigabe, ausgeführt, übergeben), Kategorie und Dringlichkeit und lässt sich nach Status filtern. Gestaltung vorerst schlicht, das Design folgt in Ticket 17.

**Blockiert durch:** 05: Freigabe anwenden

**Status:** ready-for-agent

- [ ] Die Web-App startet mit dem einen Aspire-Befehl zusammen mit allen Mocks
- [ ] Durchläufe laufen im Hintergrund, die Oberfläche blockiert nicht
- [ ] Die Ticketliste zeigt Status, Kategorie und Dringlichkeit, gelesen aus den Protokollen
- [ ] Der Statusfilter ist über die URL ansteuerbar (für die Kacheln der Startseite)
- [ ] Keine Komponentenbibliothek, keine Erklärtexte auf der Seite
