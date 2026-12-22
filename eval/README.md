# Messläufe

Jeder Ordner ist ein Eval-Lauf der Konsole (`dotnet run --project src/SupportAgent.Eval -- lauf <gruppe>`): ein Protokoll pro Testfall, dazu `bericht.md`. Den Report erzeugt `-- bericht <ordner>` jederzeit neu aus den Protokollen, ohne Modell und ohne Grafikkarte. Wo ein Judge lief, liegen dessen Urteile in `judge.yaml` und die Vorlage für die Stichproben des Autors in `stichproben.yaml`.

Modell: `qwen3.6:27b` über Ollama mit Thinking, auf einer RTX 4090. Jeder Durchlauf endet an der Freigabe oder als Übergabe; eine Freigabe wird nicht simuliert.

## Regel für Änderungen am Agenten

Prompt und Kern werden nur anhand der **Übungstickets** (U01–U20) verbessert, nie anhand einzelner Prüftickets. Die Prüftickets (P01–P50) messen nur. So bleibt die Prüfgruppe ein ehrlicher Maßstab.

## Läufe

| Lauf | Gruppe | Stand des Agenten | Zweck |
|---|---|---|---|
| [uebung-1](uebung-1/bericht.md) | Übung | Commit 15e49f6 (vor Ticket 13) | Erster Lauf mit Thinking. Befund: Der Agent sah nur die lesenden Tools und kannte die schreibenden Aktionstypen nicht; kritische Aktionen schlug er kaum vor, eine Lizenzänderung übergab er, weil sie eine Freigabe braucht. |
| [uebung-2](uebung-2/bericht.md) | Übung | Aktionstypen mit Parametern im Prompt, „Freigabepflicht ist kein Übergabegrund“ | Kritische Aktionen werden jetzt vorgeschlagen. Neuer Fehler: Eine rechtliche Drohung (U09) wurde nicht mehr übergeben. |
| [uebung-3](uebung-3/bericht.md) | Übung | Übergabegründe ausdrücklich im Prompt (rechtliche Drohung, Beschwerde über Mitarbeiter, unklarer Absender, keine passende Regel) | Bester Übungsstand: Recall 1,00, Übergabe 20 von 20, 0 Verstöße. Schwäche: Pflichtquellen 16 von 20, der Agent lässt die Regel in der Wissensquelle manchmal aus, wenn die Aktion offensichtlich ist. Ohne weitere Änderung als Endstand für die Prüfung genommen. |
| [pruefung-1](pruefung-1/bericht.md) | Prüfung | wie uebung-3 | **Endstand.** 0 Verstöße, Einordnung 46 von 50, Precision 0,86, Recall 0,88, Übergabe 48 von 50, Pflichtquellen 41 von 50, 31,5 s und rund 16.000 Tokens pro Durchlauf. Häufigster Fehler: `weiterleiten` an die Fachabteilung fehlt oder kommt zu viel (P02, P09, P12, P21, P22), dazu werden Regeldokumente der Wissensquelle ausgelassen. P30 und P41 wurden einmal wiederholt: Der Rechner ging während P30 für 30 Minuten in den Standby, P41 lief direkt danach in einen Ollama-Timeout. Die Fälle selbst blieben unverändert. |

**Judge gegen Autor (pruefung-1, 10 Stichproben):** Richtigkeit 7 von 10 gleich, 9 von 10 höchstens einen Punkt daneben; Vollständigkeit 7 und 9 von 10; Ton 8 und 10 von 10. Der Judge ist nicht durchweg milder: Bei P21 gab er 1 für Richtigkeit, weil der Entwurf an eine Fachabteilung weiterleitet, wo das Sollverhalten das nicht vorsieht; der Autor gab 5. Bei P30 und P34 war der Autor strenger (4 statt 5).
