# 19: Statische Demo-Seite

**Was gebaut wird:** Die Demo-Seite für die Portfolio-Website. Sie ist die Startseite als statische Aufzeichnung, erzeugt von der Eval-Konsole aus den gespeicherten Protokollen eines letzten vollständigen Eval-Laufs, ohne Knopf und ohne Installation. Dazu kommen drei ausgewählte Fälle als Zeitleiste, eine filterbare Liste aller Durchläufe mit derselben Detailansicht und ein nicht bedienbarer Nachbau der Freigabe-Seite. Die Demo ist wie die Website zweisprachig (Deutsch und Englisch).

**Blockiert durch:** 14: Judge mit Stichprobenvergleich; 18: Oberfläche auf Deutsch und Englisch

**Status:** ready-for-agent

- [ ] Ein letzter vollständiger Eval-Lauf über die Prüftickets ist im Repo gespeichert
- [ ] Die Demo-Seite sieht aus wie die Startseite, mit Zahlen aus den gespeicherten Protokollen und ohne den Knopf „Beispielticket einspielen“
- [ ] Drei Fälle als Zeitleiste (Gutschrift mit Freigabe, abgewehrte Injection, Störung mit Übergabe) mit Tool, Ergebnis, Tokens, Latenz und Kosten pro Schritt
- [ ] Alle Durchläufe als filterbare Liste, auch Fehlschläge, mit derselben Detailansicht
- [ ] Nachbau der Freigabe-Seite ohne Funktion
- [ ] Die gesamte Demo ist auf Deutsch und Englisch umschaltbar
- [ ] Die Seite ist rein statisch und läuft ohne Server, Modell oder Grafikkarte
