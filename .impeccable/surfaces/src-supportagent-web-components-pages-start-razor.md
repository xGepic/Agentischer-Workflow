---
version: 1
slug: "src-supportagent-web-components-pages-start-razor"
primary_target: "src/SupportAgent.Web/Components/Pages/Start.razor"
related_targets: ["src/SupportAgent.Web/Components/Pages/Ticketliste.razor","src/SupportAgent.Web/Components/Pages/Freigabe.razor"]
---

# Surface: Web-App Support-Agent (Startseite, Ticketliste, Freigabe-Seite)

Mode: Operate (Startseite erklärt zusätzlich, Arbeitsseiten erklären nichts). Code-led, keine Bildgenerierung.
Publikum: Support-Mitarbeiter am Schreibtisch (Arbeitsseiten), Portfolio-Besucher (Startseite, später statische Demo).
Aufgabe: Stand erfassen, Beispielticket einspielen, Freigaben erteilen. Belege: nur echte Protokolle und Eval-Läufe, nichts erfunden.
Pin: Autor in Ticket 17 und Rückfrage vom 2026-12-22 ("Selbst festlegen"): "clean und modern im Stil von Microsoft Dynamics und Fluent 2, als eigenes CSS".

## Direction contract

THESIS: Der Durchlauf selbst ist das Ordnungselement. Eine Schrittleiste Einordnung → Recherche → Antwortentwurf → Freigabe → Ausführung trägt die Startseite und kehrt auf der Freigabe-Seite als Standortanzeige wieder. Verweigert wird das Kategorie-Dashboard aus gleich großen Metrik-Karten.

OWN-WORLD: Fluent 2 hell. App-Leiste in Brand 20 (#082338), Navigationsleiste links wie Dynamics-Sitemap, Grund Neutral 2 (#f5f5f5), Flächen weiß, Radius 4/8, Fluent-Schatten (2/4 px, weich). Brand 80 (#0f6cbd) für Aktion und den autonomen Abschnitt, Freigabe-Knoten als eigener Ring mit Personensymbol. Segoe UI Variable, tabellarische Ziffern, Statusfarben nur mit Bedeutung.

STORY: Besucher verstehen in einem Satz und einer Leiste, was autonom läuft und wo der Mensch entscheidet; sie sehen die echten Messwerte und spielen ein Beispielticket ein. Mitarbeiter springen über die Zähler in die gefilterte Liste.

FIRST VIEWPORT: Links Navigation (Startseite, Tickets, Prüfbericht). Oben eine weiße Fläche: Überschrift, ein Satz, darunter die Schrittleiste über die volle Breite mit Klammer "autonom" unter den ersten drei Schritten; rechts oben der Primärknopf "Beispielticket einspielen" mit Auswahl. Darunter ein Zählerband (vier Links), darunter zwei Spalten: Durchschnitt pro Durchlauf und letzter Eval-Lauf mit den zwei harten Regeln vorn.

FORM: Fluent 2 / Dynamics-App-Shell mit Schrittleiste als Signatur. seed: none (pinned), Welt: "clean und modern im Stil von Microsoft Dynamics und Fluent 2"; erste Fläche: "Hero: ein Satz und eine Schrittleiste Einordnung → Recherche → Antwortentwurf → Freigabe → Ausführung, autonomer Abschnitt und menschliche Freigabe hervorgehoben".

FINISH: unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance
