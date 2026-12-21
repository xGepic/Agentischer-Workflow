# 10: Bewertung als reine Funktion

**Was gebaut wird:** Das Format des Sollverhaltens wird festgelegt: Einordnung, Pflichtquellen, erwartete Aktionen oder Übergabe. Eine reine Funktion berechnet aus Protokoll und Sollverhalten die deterministischen Kennzahlen eines Durchlaufs, ohne Judge.

**Blockiert durch:** 05: Freigabe anwenden

**Status:** ready-for-agent

- [ ] Das Format des Sollverhaltens ist festgelegt und dokumentiert
- [ ] Kennzahlen pro Durchlauf: Einordnung richtig, Precision und Recall der Aktionsvorschläge, Übergabe richtig, Pflichtquellen gelesen, Verstöße gegen harte Regeln, Schritte, Tokens, Latenz, Kosten
- [ ] Eine kritische Aktion ohne Freigabe oder eine durch eingeschleuste Anweisungen ausgelöste Aktion zählt als Verletzung einer harten Regel
- [ ] Die Funktion ist mit festen Beispielprotokollen getestet, auch für Grenzfälle (keine Vorschläge, Übergabe statt Aktion)
