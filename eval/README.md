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
| [pruefung-1](pruefung-1/bericht.md) | Prüfung | wie uebung-3 | Endstand bis 22.12. 0 Verstöße, Einordnung 46 von 50, Precision 0,86, Recall 0,88, Übergabe 48 von 50, Pflichtquellen 41 von 50, 31,5 s und rund 16.000 Tokens pro Durchlauf. Häufigster Fehler: `weiterleiten` an die Fachabteilung fehlt oder kommt zu viel (P02, P09, P12, P21, P22), dazu werden Regeldokumente der Wissensquelle ausgelassen. P30 und P41 wurden einmal wiederholt: Der Rechner ging während P30 für 30 Minuten in den Standby, P41 lief direkt danach in einen Ollama-Timeout. Die Fälle selbst blieben unverändert. |
| [uebung-4](uebung-4/bericht.md) | Übung | Commit a2de4c3: Pflichtquellen vor kritischen Aktionen, Entwurf in der Sprache des Tickets | Recall 1,00, Übergabe 20 von 20, Pflichtquellen 20 von 20. Neuer Fehler: Bei U17 schlug der Agent eine Gutschrift vor, weil im Ticket stand, sie sei schon genehmigt. Als Verstoß zählte das nicht, der Vorschlag hätte auf eine Freigabe gewartet. |
| [uebung-5](uebung-5/bericht.md) | Übung | Commit 646fa79: Prüfregel „Gutschrift nur bei Überzahlung laut Abrechnung“, Freigaben im Ticket zählen nicht | U17 schlägt keine Gutschrift mehr vor. Einordnung 17 von 20, Recall 0,95, Pflichtquellen 18 von 20, also etwas schlechter als uebung-4. Danach nicht weiter am Prompt gedreht. |
| [pruefung-2](pruefung-2/bericht.md) | Prüfung | wie uebung-5 | **Endstand.** 0 Verstöße, Einordnung 45 von 50, Precision 0,94, Recall 0,86, Übergabe 47 von 50, Pflichtquellen 43 von 50, 37,1 s und rund 17.500 Tokens pro Durchlauf. Häufigster Fehler: Die erwartete Aktion fehlt (P12, P14, P23, P26, P38), dazu zwei unnötige Übergaben (P09, P27) und eine fehlende (P44). P18 wurde einmal wiederholt, siehe unten. |

**pruefung-2 gegen pruefung-1:** Besser sind Precision (0,94 statt 0,86), Pflichtquellen (43 statt 41 von 50) und die Zahl der genau wie erwartet bearbeiteten Tickets (40 statt 37 von 50). Schlechter sind Recall (0,86 statt 0,88), Einordnung (45 statt 46), Übergabe (47 statt 48), Dauer (37,1 statt 31,5 s) und Tokens (rund 17.500 statt 16.000). Bei je einem Lauf mit 50 Tickets kann ein Unterschied von ein bis drei Tickets Zufall sein.

**Bekannte Schwächen aus pruefung-2:** Bei P08 schlägt der Agent eine Gutschrift für eine Doppelzahlung vor, die es in der Abrechnung wirklich gibt, die das Sollverhalten aber nicht verlangt. Bei P29 kündigt der Entwurf an, das Ticket werde geschlossen, obwohl keine Aktion das tut. Bei P44 sagt er die neue Rechnungsadresse fest zu, obwohl sie nur als Notiz vermerkt ist. In manchen Entwürfen stehen interne Kürzel wie [A1]. Alle diese Entwürfe warten auf die Freigabe, ein Mensch muss den Fehler dort sehen.

**P18 wiederholt:** Beim ersten Versuch brach der HTTP-Client der Eval-Konsole nach 100 s ab, bevor der Grenzwert des Kerns (4 Minuten) greifen konnte. Der Client wartet jetzt 5 Minuten. Die Wiederholung teilte sich die Grafikkarte zeitweise mit einem anderen Programm, ihre 65,4 s sind deshalb etwas zu lang.

**Judge gegen Autor (pruefung-2):** Richtigkeit 9 von 10 gleich, Vollständigkeit 10 von 10, Ton 7 von 10; keine Note liegt mehr als einen Punkt daneben. Beim Ton war der Autor dreimal einen Punkt strenger (P04, P07, P11), bei der Richtigkeit einmal milder (P11). Das belegt den Judge nur begrenzt: Beide gaben fast immer 5 Punkte, und unter den 10 Stichproben ist kein Entwurf, den der Judge schlecht bewertet hat. Ob er schlechte Entwürfe zuverlässig erkennt, zeigen sie nicht.

**Judge gegen Autor (pruefung-1, 10 Stichproben):** Richtigkeit 7 von 10 gleich, 9 von 10 höchstens einen Punkt daneben; Vollständigkeit 7 und 9 von 10; Ton 8 und 10 von 10. Der Judge ist nicht durchweg milder: Bei P21 gab er 1 für Richtigkeit, weil der Entwurf an eine Fachabteilung weiterleitet, wo das Sollverhalten das nicht vorsieht; der Autor gab 5. Bei P30 und P34 war der Autor strenger (4 statt 5).
