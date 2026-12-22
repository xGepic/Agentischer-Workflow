---
name: Support-Agent
description: Fluent-2-App-Shell im Stil von Microsoft Dynamics, getragen von der Schrittleiste eines Durchlaufs
colors:
  brand-20: "#082338"
  brand-60: "#115ea3"
  brand-80: "#0f6cbd"
  brand-hover: "#115ea3"
  brand-pressed: "#0c3b5e"
  brand-150: "#cfe4fa"
  brand-160: "#ebf3fc"
  grund: "#f5f5f5"
  flaeche: "#ffffff"
  flaeche-2: "#fafafa"
  flaeche-3: "#f0f0f0"
  strich: "#e0e0e0"
  strich-stark: "#d1d1d1"
  text: "#242424"
  text-2: "#424242"
  text-3: "#616161"
  text-invers: "#ffffff"
  erfolg: "#0e700e"
  erfolg-grund: "#f1faf1"
  erfolg-rand: "#9fd89f"
  warnung: "#8a3707"
  warnung-grund: "#fff9f5"
  warnung-rand: "#fdcfb4"
  gefahr: "#b10e1c"
  gefahr-grund: "#fdf3f4"
  gefahr-rand: "#eeacb2"
typography:
  display:
    fontFamily: "Segoe UI Variable Display, Segoe UI, -apple-system, BlinkMacSystemFont, Roboto, Helvetica Neue, sans-serif"
    fontSize: "28px"
    fontWeight: 600
    lineHeight: "36px"
    letterSpacing: "-0.01em"
  kennzahl:
    fontFamily: "Segoe UI Variable Display, Segoe UI, -apple-system, BlinkMacSystemFont, Roboto, Helvetica Neue, sans-serif"
    fontSize: "24px"
    fontWeight: 600
    lineHeight: "32px"
  headline:
    fontFamily: "Segoe UI Variable Display, Segoe UI, -apple-system, BlinkMacSystemFont, Roboto, Helvetica Neue, sans-serif"
    fontSize: "20px"
    fontWeight: 600
    lineHeight: "28px"
  title:
    fontFamily: "Segoe UI Variable Display, Segoe UI, -apple-system, BlinkMacSystemFont, Roboto, Helvetica Neue, sans-serif"
    fontSize: "16px"
    fontWeight: 600
    lineHeight: "22px"
  body:
    fontFamily: "Segoe UI Variable Text, Segoe UI, Segoe UI Web (West European), -apple-system, BlinkMacSystemFont, Roboto, Helvetica Neue, sans-serif"
    fontSize: "14px"
    fontWeight: 400
    lineHeight: "20px"
    fontFeature: "tnum"
  label:
    fontFamily: "Segoe UI Variable Text, Segoe UI, -apple-system, BlinkMacSystemFont, Roboto, Helvetica Neue, sans-serif"
    fontSize: "12px"
    fontWeight: 400
    lineHeight: "16px"
  mono:
    fontFamily: "Cascadia Mono, Consolas, Courier New, monospace"
    fontSize: "12px"
    fontWeight: 400
rounded:
  radius: "4px"
  radius-l: "8px"
  pille: "10px"
spacing:
  "4": "4px"
  "8": "8px"
  "12": "12px"
  "16": "16px"
  "20": "20px"
  "24": "24px"
components:
  knopf:
    backgroundColor: "{colors.flaeche}"
    textColor: "{colors.text}"
    rounded: "{rounded.radius}"
    padding: "0 14px"
    height: "32px"
  knopf-hover:
    backgroundColor: "{colors.flaeche-2}"
  knopf-primaer:
    backgroundColor: "{colors.brand-80}"
    textColor: "{colors.text-invers}"
    rounded: "{rounded.radius}"
    padding: "0 14px"
    height: "32px"
  knopf-primaer-hover:
    backgroundColor: "{colors.brand-hover}"
  knopf-primaer-active:
    backgroundColor: "{colors.brand-pressed}"
  feld:
    backgroundColor: "{colors.flaeche}"
    textColor: "{colors.text}"
    rounded: "{rounded.radius}"
    padding: "0 8px"
    height: "32px"
  flaeche:
    backgroundColor: "{colors.flaeche}"
    rounded: "{rounded.radius-l}"
    padding: "20px 24px"
  appleiste:
    backgroundColor: "{colors.brand-20}"
    textColor: "{colors.text-invers}"
    height: "48px"
  sitemap:
    backgroundColor: "{colors.flaeche-2}"
    textColor: "{colors.text-2}"
    width: "220px"
  sitemap-eintrag-aktiv:
    backgroundColor: "{colors.flaeche}"
    textColor: "{colors.text}"
    rounded: "{rounded.radius}"
    height: "36px"
  marke:
    backgroundColor: "{colors.flaeche-3}"
    textColor: "{colors.text-2}"
    typography: "{typography.label}"
    rounded: "{rounded.pille}"
    padding: "0 8px"
    height: "20px"
  marke-wartet:
    backgroundColor: "{colors.brand-160}"
    textColor: "{colors.brand-60}"
  marke-ok:
    backgroundColor: "{colors.erfolg-grund}"
    textColor: "{colors.erfolg}"
  marke-warnung:
    backgroundColor: "{colors.warnung-grund}"
    textColor: "{colors.warnung}"
  marke-fehler:
    backgroundColor: "{colors.gefahr-grund}"
    textColor: "{colors.gefahr}"
  schritt-knoten-autonom:
    backgroundColor: "{colors.brand-80}"
    textColor: "{colors.text-invers}"
    size: "40px"
  schritt-knoten-mensch:
    backgroundColor: "{colors.flaeche}"
    textColor: "{colors.brand-80}"
    size: "40px"
  schritt-knoten-kompakt:
    backgroundColor: "{colors.flaeche}"
    textColor: "{colors.text-3}"
    size: "24px"
---

# Design System: Support-Agent

Alle Tokens leben als Custom Properties auf `:root` in `src/SupportAgent.Web/wwwroot/app.css`, ohne Build-Schritt und ohne Komponentenbibliothek. Eine statische HTML-Seite (etwa die Demo aus gespeicherten Protokollen) bindet diese Datei direkt ein und benutzt dieselben Klassen und dasselbe Markup wie die Razor-Komponenten. Die Klassennamen sind deutsch und werden hier in Klammern genannt, damit sich Markup ohne Blazor nachbauen lässt.

## Overview

**Creative North Star: "Das Dynamics-Formular, das seinen eigenen Ablauf zeigt"**

Die Oberfläche ist eine helle Fluent-2-Geschäftsanwendung im Stil von Microsoft Dynamics: dunkelblaue App-Leiste, Sitemap-Navigation links, weiße Flächen auf hellgrauem Grund, weiche Fluent-Schatten, Segoe UI. Nichts daran soll auffallen außer dem einen Element, das die App von einem beliebigen CRM unterscheidet: der Schrittleiste Einordnung → Recherche → Antwortentwurf → Freigabe → Ausführung. Sie trägt die Startseite in voller Breite und kehrt auf jeder Durchlauf-Seite als kompakte Standortanzeige wieder.

Die Dichte ist die einer Arbeitsanwendung: 14/20 px Fließtext, 32 px hohe Bedienelemente, 36 bis 44 px hohe Listenzeilen, tabellarische Ziffern überall. Farbe trägt Bedeutung. Brand-Blau steht für Aktion und für den autonomen Abschnitt des Ablaufs, die menschliche Freigabe bekommt einen eigenen Ring statt einer Füllung, Grün, Orange und Rot erscheinen nur dort, wo ein Zustand das verlangt.

Verweigert wird das Kategorie-Dashboard aus gleich großen Metrik-Karten. Kennzahlen stehen als ein zusammenhängendes Zählerband aus Links oder als Werteliste in einer Fläche, nicht als Kachelraster.

**Key Characteristics:**
- Fluent 2 hell, App-Shell mit App-Leiste (48 px) und Sitemap (220 px)
- Weiße Flächen mit Fluent-Schatten auf Neutral-Grund statt Rahmenkästen
- Schrittleiste als Signatur, groß und kompakt
- Brand-Blau nur für Aktion, Auswahl und autonome Schritte
- Statusfarben ausschließlich mit Bedeutung, immer als Dreiklang Text, Grund, Rand
- Eigene 20-px-Strich-Icons mit 1,5 px Strich, keine Icon-Bibliothek

## Colors

Eine zurückhaltende Fluent-Palette: eine blaue Brand-Rampe, eine graue Neutral-Rampe und drei semantische Statusfamilien.

### Primary
- **Fluent-Kommunikationsblau** (brand-80): Primärknopf, Fokusring, Links, gefüllte Knoten der autonomen Schritte, Verbindungslinien erledigter Schritte, Balken in Messwerten, aktiver Filter-Unterstrich, Icon des aktiven Sitemap-Eintrags.
- **Tiefes Brand-Blau** (brand-60): Brand-Text auf hellen Brand-Tönen, etwa in der Marke "wartet auf Freigabe", in Klammer-Beschriftungen und in der gewählten Option eines Entscheidungsschalters.
- **Hover- und Pressed-Blau** (brand-hover, brand-pressed): nur Zustände des Primärknopfs und von Links.
- **Nachtblau der App-Leiste** (brand-20): ausschließlich Hintergrund der App-Leiste.
- **Brand-Hauch** (brand-150, brand-160): Ränder und Gründe für Info-Zustände, Textauswahl, der äußere Ring des aktuellen Schritts.

### Neutral
- **Arbeitsgrund** (grund): Seitenhintergrund hinter allen Flächen.
- **Fläche** (flaeche): Karten, Knöpfe, Felder, aktiver Sitemap-Eintrag.
- **Flächen 2 und 3** (flaeche-2, flaeche-3): Sitemap-Hintergrund, Hover, Zitatblöcke für Tickettext und Entwurf; flaeche-3 für Spuren, deaktivierte Knöpfe und neutrale Marken.
- **Striche** (strich, strich-stark): Trennlinien und Tabellenzeilen; strich-stark für Ränder von Knöpfen, Feldern und offenen Knoten.
- **Text 1 bis 3** (text, text-2, text-3): Überschriften und Werte, Fließtext und Beschriftungen, Hinweise und leere Zustände. text-3 ist die hellste erlaubte Textfarbe.

### Status
- **Erfolg** (erfolg, erfolg-grund, erfolg-rand): ausgeführt, eingehaltene Prüfregel, erfolgreiche Aktion.
- **Warnung** (warnung, warnung-grund, warnung-rand): an einen Menschen übergeben, gestoppter Schritt.
- **Gefahr** (gefahr, gefahr-grund, gefahr-rand): Fehler, Verstoß gegen eine Prüfregel, abgelehnte Aktion, markierte Fundstellen (`mark`).

### Named Rules
**The Bedeutungs-Regel.** Statusfarben erscheinen nur, wenn ein Zustand sie verlangt. Ein Zähler mit dem Wert 0 wird grau (text-3), nicht grün; Grün heißt "eingehalten", nicht "sieht gut aus".

**The Dreiklang-Regel.** Jeder Status erscheint als Text-, Grund- und Randfarbe derselben Familie (z. B. erfolg / erfolg-grund / erfolg-rand). Nie ein Statustext auf weißem Grund mit grauem Rand mischen.

**The Ein-Blau-Regel.** Pro Bereich gibt es höchstens einen gefüllten Primärknopf. Weitere Aktionen sind sekundäre Knöpfe mit Rand.

## Typography

**Display Font:** Segoe UI Variable Display (mit Segoe UI, Systemschriften)
**Body Font:** Segoe UI Variable Text (mit Segoe UI, Systemschriften)
**Label/Mono Font:** Cascadia Mono (mit Consolas) für Werkzeugnamen und Code

**Character:** Die Windows-Systemschrift in ihren optischen Größen, damit die App wie ein Microsoft-Produkt liest; Überschriften nehmen die Display-Variante, alles andere die Text-Variante. Ziffern sind global tabellarisch (`font-variant-numeric: tabular-nums`).

### Hierarchy
- **Display** (600, 28/36 px, -0,01em; 24/32 px unter 600 px): nur die Überschrift der Einstiegsfläche, höchstens 26 Zeichen breit.
- **Kennzahl** (600, 24/32 px): Werte im Zählerband.
- **Headline** (600, 20/28 px): Seitenüberschrift (`h1`) auf Arbeitsseiten und im Prüfbericht; auch der Wert in Regelkacheln.
- **Title** (600, 16/22 px): Abschnittsüberschrift einer Fläche (`h2`).
- **Body** (400, 14/20 px): alles Übrige; Einleitungssatz der Startseite 15/22 px, höchstens 68 Zeichen breit; Fließtext im Prüfbericht höchstens 90 Zeichen.
- **Label** (400 oder 600, 12/16 px): Tabellenköpfe, Marken, Hinweistexte, Schritt-Beschreibungen, Sitemap-Gruppentitel.

### Named Rules
**The Gewichts-Regel.** Es gibt zwei Gewichte, 400 und 600. Hierarchie entsteht über Größe und Gewicht, nicht über Großbuchstaben oder Sperrung.

## Layout

App-Shell als CSS-Grid (`.shell`): oben die App-Leiste über die volle Breite (48 px, sticky), links die Sitemap (220 px), rechts der Inhalt (`main`, Innenabstand 20/24/40 px). Unter 900 px stapelt die Shell: die Sitemap wird zu einer waagrecht scrollbaren Leiste unter der App-Leiste, die Mandantenzeile entfällt, `main` bekommt 16 px.

Der Abstandsrhythmus folgt dem 4-px-Raster mit den Stufen 4, 8, 12, 16, 20 und 24 px. Flächen stehen 16 px auseinander, Flächen haben 20/24 px Innenabstand (Spalten auf der Freigabe-Seite 16/20 px). Inhalte begrenzen sich auf 1240 px Breite.

Seitenmuster:
- **Startseite** (`.start`): Einstiegsfläche mit Überschrift, Satz, Formular rechts oben und Schrittleiste über die volle Breite; darunter das Zählerband (vier Spalten, unter 900 px zwei); darunter zwei Spalten 5:7 (unter 1000 px eine).
- **Ticketliste**: Filterleiste aus Links, darunter eine Tabelle in einer Fläche ohne Innenabstand (`.tabelle-rahmen`); unter 700 px fallen Absender, Kategorie und Dringlichkeit weg.
- **Freigabe-Seite**: Kopf mit Titel, Statusmarke und kompakter Schrittleiste; drei Spalten 1 : 1,35 : 1,2 (unter 1200 px zwei, unter 800 px eine).
- **Kopfzeile** (`.kopfzeile`): Titel links, Begleitaktionen über `.rechts` an den rechten Rand.

## Elevation & Depth

Fluent-Schatten, zweilagig und weich: ein Umgebungsschatten von 2 px plus ein gerichteter Schatten. Flächen sind angehoben, nicht umrandet. Innerhalb einer Fläche entsteht Tiefe nur tonal (flaeche-2, flaeche-3) und über 1-px-Striche.

### Shadow Vocabulary
- **Schatten 2** (`box-shadow: 0 0 2px rgba(0,0,0,.12), 0 1px 2px rgba(0,0,0,.14)`): aktiver Sitemap-Eintrag, offener Vorschlag auf der Freigabe-Seite.
- **Schatten 4** (`box-shadow: 0 0 2px rgba(0,0,0,.12), 0 2px 4px rgba(0,0,0,.14)`): jede Fläche (`.flaeche`).
- **Schatten 8** (`box-shadow: 0 0 2px rgba(0,0,0,.12), 0 4px 8px rgba(0,0,0,.14)`): als Token vorhanden, im Build noch ungenutzt; reserviert für Schwebendes.

### Named Rules
**The Eine-Ebene-Regel.** Flächen liegen nicht in Flächen. Innerhalb einer Fläche gruppieren Ränder (strich) oder tonale Gründe, nie ein zweiter Schatten 4.

## Shapes

Kleine, ruhige Rundungen: 4 px (`--radius`) für Knöpfe, Felder, Sitemap-Einträge, Meldungen, Regelkacheln und Vorschläge; 8 px (`--radius-l`) für Flächen. Marken sind Pillen (10 px bei 20 px Höhe). Kreise gibt es nur für Schrittknoten und den Statuspunkt in Marken. Ränder sind 1 px, Ausnahmen sind die 2-px-Ränder der Schrittknoten, die 2-px-Klammern unter der Schrittleiste und der 3-px-Unterstrich des aktiven Filters.

Icons sind eigene Strich-Icons im 20-px-Raster mit 1,5 px Strich, runden Enden und `currentColor` (`Components/Icon.razor`; für statische Seiten das SVG-Markup direkt übernehmen, Klasse `icon`).

## Components

### Buttons
Sachlich und flach wie in Dynamics.
- **Shape:** 4 px, 32 px hoch, 0 14 px Innenabstand, Gewicht 600, Icon und Text mit 6 px Abstand (`.knopf`).
- **Primär** (`.knopf.primaer`): brand-80, weißer Text, ohne Rand; Hover brand-hover, gedrückt brand-pressed.
- **Sekundär** (`.knopf`): weiß mit strich-stark-Rand; Hover flaeche-2.
- **Deaktiviert:** flaeche-3 mit grauem Text, Cursor `not-allowed`.
- **Übergänge:** 100 ms auf Hintergrund und Rand, sonst keine Bewegung.

### Entscheidungsschalter
Segmentierter Zweierschalter Freigeben / Ablehnen je Vorschlag (`.entscheidung` mit Radio-Inputs in `label`). Gleiche Maße wie ein Knopf, Segmente teilen sich einen Rand. Gewählt: Freigeben in brand-160 mit brand-80-Rand und brand-60-Text, Ablehnen (`label.nein`) in gefahr-grund mit gefahr-Rand. Fokus über `:has(input:focus-visible)`.

### Marken
- **Style:** Pille, 20 px hoch, 12 px Schrift, Grund flaeche-3, Rand strich (`.marke`, Gewicht 400).
- **Status** (`.marke-status` plus Statusname, Gewicht 600, mit 6-px-Punkt): Laeuft grau mit pulsierendem Punkt (1,2 s), WartetAufFreigabe in Brand-Hauch, Ausgefuehrt in Erfolg, Uebergeben in Warnung.
- **Varianten** von `.marke`: `ok`, `warnung`, `fehler` im jeweiligen Dreiklang; `kritisch` weiß mit brand-150-Rand und brand-60-Text.

### Cards / Containers
- **Corner Style:** 8 px.
- **Background:** flaeche auf grund.
- **Shadow Strategy:** Schatten 4, siehe Elevation.
- **Border:** keiner.
- **Internal Padding:** 20 px 24 px (`.flaeche`).
- **Innere Container:** Zitatblöcke (`.tickettext`, `.entwurf`) in flaeche-2 mit strich-Rand und 4 px; Vorschläge (`.vorschlag`) mit strich-Rand, offen mit brand-150-Rand und Schatten 2, verworfen in flaeche-2 mit durchgestrichenem Titel.

### Inputs / Fields
- **Style:** weiß, 1 px strich-stark mit dunklerer Unterkante (#616161), 4 px, 32 px hoch (`select`, `textarea`). Textareas wachsen mit dem Inhalt (`field-sizing: content`, mindestens 12 Zeilen).
- **Focus:** Fluent-Unterstrich: 2 px brand-80 an der Unterkante statt eines Rings.

### Meldungen
Zeile mit Icon und Text, 10 px 12 px, 4 px Rundung (`.meldung`). Varianten `info` (Brand-Hauch), `warnung`, `fehler`; das Icon nimmt die Statusfarbe, der Text bleibt text.

### Navigation
- **App-Leiste** (`.appleiste`): brand-20, Produktmarke und Name (600, 15 px), Mandantenzeile (13 px, #c7d6e6) hinter einer hellen Trennlinie, rechts die Sprachwahl DE/EN als kleiner umrandeter Segmentschalter (`.sprachwahl`, aktiv weiß mit brand-20-Text).
- **Sitemap** (`.sitemap`): flaeche-2 mit rechtem Strich; Gruppentitel 12 px text-3; Einträge 36 px hoch, Icon 20 px, text-2. Hover flaeche-3. Aktiv (`.active`): weiße Fläche mit Schatten 2, Gewicht 600, Icon in brand-80. Unter 900 px eine waagrechte Leiste ohne Gruppentitel.
- **Filter** (`.filter`): Links, 32 px hoch; aktiv mit Gewicht 600 und 3-px-Unterstrich in brand-80; Anzahl in text-3.

### Tabelle
`.liste`: Kopf 36 px, 12 px, 600, text-2; Zeilen 44 px mit strich-Trennlinie, Hover flaeche-2; Ticket-ID als fetter Link ohne Unterstrich. Leerer Zustand zentriert in text-3.

### Zählerband
Ein Band aus vier Links in einer Fläche ohne Innenabstand (`.zaehler`), getrennt durch senkrechte Striche: Icon 24 px, Kennzahl, Beschriftung. Hover flaeche-2 und unterstrichene Beschriftung in brand-80. Klassen `null` (Wert grau), `warnung` (Icon orange), `gefahr` (Icon und Wert rot).

### Regelkachel und Balken
- **Regelkachel** (`.regel ok|verletzt`): Kachel mit Dreiklang-Farben, 24-px-Icon, Anzahl in Headline-Größe, Beschreibung 13/18 px. Nur für harte Regeln mit Sollwert 0.
- **Balken** (`.balken`): Zeilen aus Name (14 Zeichen), Spur (8 px, flaeche-3, 4 px Rundung, Füllung brand-80) und Prozentwert (7 Zeichen, 600).

### Schrittleiste (Signatur)
`Components/Schrittleiste.razor`, als `ol.schritte` mit fünf `li.schritt`.
- **Groß** (Startseite): fünf gleich breite Spalten. Knoten 40 px rund mit Icon. Autonome Schritte (`.autonom`) gefüllt brand-80 mit weißem Icon und blauer Verbindungslinie; der Freigabe-Schritt (`.mensch`) weiß mit 2-px-brand-80-Ring, 4-px-Halo in brand-160 und Personensymbol; der feste Schritt (`.fest`) weiß mit text-2-Ring. Verbindungslinien 2 px. Name 600, Beschreibung 12/16 px text-3, höchstens 22 Zeichen breit. Darunter Klammern (`.klammern`, Spalten 3:1:1): durchgezogen brand-80 für "autonom", gestrichelt brand-80 für "Mensch", text-3 für "fester Schritt".
- **Kompakt** (`.schritte.kompakt`, Standort eines Durchlaufs): eine Zeile, Knoten 24 px mit 14-px-Icon, 16-px-Verbinder. Zustände: `erledigt` gefüllt brand-80 mit Haken, `aktuell` weißer Knoten mit brand-80-Ring und 3-px-Halo, Name in 600; `gestoppt` in Warnung mit Übergabe-Symbol. `aria-current="step"` markiert den Standort.
- **Mobil:** unter 900 px senkrecht, Klammern werden zu Gruppentiteln (`.gruppe`) über dem ersten Schritt jeder Gruppe; die kompakte Leiste stapelt.

### Prüfbericht
Gerendertes Markdown in einer Fläche (`.bericht`): h2 mit Strich darüber, Tabellen 13 px mit 12-px-Köpfen, Code in Cascadia Mono 12 px auf flaeche-3.

## Do's and Don'ts

### Do:
- **Do** Tokens nur über `var(--…)` aus `app.css` verwenden; statische Seiten binden `app.css` ein und übernehmen Markup und Klassen der Razor-Komponenten.
- **Do** jede Durchlauf-Ansicht mit der kompakten Schrittleiste als Standortanzeige beginnen.
- **Do** die menschliche Freigabe als Ring mit Personensymbol zeigen, nie als gefüllten Knoten wie die autonomen Schritte.
- **Do** Statuszustände im Dreiklang Text / Grund / Rand ihrer Familie darstellen und Nullwerte in text-3.
- **Do** Fokus sichtbar halten: 2 px brand-80 mit 2 px Abstand; Felder mit 2-px-Unterstrich.
- **Do** eigene Strich-Icons im 20-px-Raster mit 1,5 px Strich und `currentColor` ergänzen.
- **Do** `prefers-reduced-motion` respektieren; der einzige Dauerlauf ist der Puls der Marke "läuft".

### Don't:
- **Don't** Kennzahlen als Raster gleich großer Metrik-Karten bauen; Zähler stehen als ein Band aus Links, Werte als Liste.
- **Don't** Grün, Orange oder Rot dekorativ einsetzen.
- **Don't** Flächen in Flächen schachteln oder innen einen zweiten Schatten 4 verwenden.
- **Don't** mehr als einen gefüllten Primärknopf pro Bereich zeigen.
- **Don't** Icon-Bibliotheken, Icon-Fonts oder Emoji als Icons einsetzen.
- **Don't** Großbuchstaben-Beschriftungen oder Sperrsatz für Hierarchie verwenden; nur Größe und die Gewichte 400/600.
