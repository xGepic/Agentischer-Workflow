# 13: Eval-Konsole und Report

**Was gebaut wird:** Eine Konsolen-App spielt das Testset nacheinander gegen das echte Modell durch. Vor jedem Durchlauf setzt sie die Mocks zurück und schaltet die vorgesehenen Störungen ein. Jeder Durchlauf stoppt an der Freigabe, ohne simulierte Freigabe, und seine Vorschläge werden mit dem Sollverhalten verglichen. Die Protokolle landen im Repo, daraus entsteht ein Report, den jeder ohne Grafikkarte nachprüfen kann.

**Blockiert durch:** 07: Robustheit: Grenzwerte, Retries, Kürzung; 08: Eingangsschutz; 09: Telemetrie und hypothetische Kosten; 12: Testset: 70 Testfälle mit Sollverhalten

**Status:** ready-for-agent

- [ ] Die Konsole läuft wahlweise über Übungs- oder Prüftickets
- [ ] Mocks werden pro Durchlauf zurückgesetzt, Störungen gezielt pro Testfall eingeschaltet
- [ ] Jeder Durchlauf endet spätestens an der Freigabe
- [ ] Alle Protokolle eines Eval-Laufs werden im Repo gespeichert
- [ ] Der Report zeigt die Kennzahlen aus Ticket 10 pro Testfall und als Summe, die beiden harten Regeln getrennt hervorgehoben und die Kosten als hypothetisch gekennzeichnet
- [ ] Der Report lässt sich aus gespeicherten Protokollen neu erzeugen, ohne Modell
