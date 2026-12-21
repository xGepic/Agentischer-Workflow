# 09: Telemetrie und hypothetische Kosten

**Was gebaut wird:** Jeder Modell- und Tool-Aufruf erscheint als Span nach den OpenTelemetry-GenAI-Konventionen im Aspire-Dashboard. Das Protokoll enthält pro Schritt und pro Durchlauf Tokens, Latenz und hypothetische Kosten. Die Kosten rechnen die Tokens mit dem Listenpreis eines günstigen aktuellen Cloud-Modells um.

**Blockiert durch:** 02: Tracer Bullet: Durchlauf endet als Übergabe

**Status:** ready-for-agent

- [ ] Modell- und Tool-Aufrufe sind als Spans mit GenAI-Attributen im Aspire-Dashboard sichtbar
- [ ] Jeder Durchlauf hat eine Trace-ID im Protokoll, über die er im Dashboard zu finden ist
- [ ] Das Protokoll enthält Tokens (Ein- und Ausgabe), Latenz und hypothetische Kosten pro Schritt und als Summe
- [ ] Der Preis ist bei der Umsetzung nachgeschlagen und steht mit Modell, Datum und Quelle in der Konfiguration
- [ ] Die Kosten sind überall als hypothetisch gekennzeichnet (ADR 0003)
