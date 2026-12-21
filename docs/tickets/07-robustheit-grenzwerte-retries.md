# 07: Robustheit: Grenzwerte, Retries, Kürzung

**Was gebaut wird:** Kein Durchlauf bleibt hängen, und keine Störung erzeugt falsche Vorschläge. Jeder Mock bekommt einen Störungsschalter (Ausfall für eine bestimmte Zahl von Aufrufen oder dauerhaft). Fehlgeschlagene Tool-Aufrufe werden über die Resilience-Bibliotheken wiederholt, Grenzwerte für Schritte, Tokens und Zeit beenden den Durchlauf als Übergabe, und lange Tool-Ergebnisse werden gekürzt.

**Blockiert durch:** 03: Unkritische Aktionen werden sofort ausgeführt

**Status:** ready-for-agent

- [ ] Ein fehlgeschlagener Tool-Aufruf wird zweimal mit Backoff wiederholt. Gelingt er danach, läuft der Durchlauf normal weiter
- [ ] Bleibt ein System dauerhaft nicht erreichbar, endet der Durchlauf als Übergabe mit Grund
- [ ] Ein ungültiger Tool-Aufruf des Modells geht einmal als Fehlermeldung an das Modell zurück und zählt gegen den Grenzwert
- [ ] Wird der Grenzwert für Tool-Aufrufe, Tokens oder Zeit überschritten, endet der Durchlauf als Übergabe (Werte aus dem Spike)
- [ ] Tool-Ergebnisse werden auf etwa 4.000 Zeichen gekürzt, und die Kürzung ist im Protokoll vermerkt
- [ ] Tests decken jeden Grenzwert, Retry mit Erfolg, Retry mit Übergabe, Selbstkorrektur und Kürzung ab
