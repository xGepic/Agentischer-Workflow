# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Stack

Blazor (.NET 11), statisches Server-Side Rendering mit Formularen, ohne Komponentenbibliothek. Eigenes CSS mit Design-Tokens. Dieselben Styles dienen später der statischen Demo-Seite, die aus gespeicherten Protokollen erzeugt wird.

## Users

- **Support-Mitarbeiter** der fiktiven Brennholz Software GmbH (primär): bearbeiten am Schreibtisch über den Tag verteilt viele Tickets. Sie prüfen Antwortentwürfe und Aktionsvorschläge des Agenten, geben einzeln frei oder lehnen ab und übernehmen Übergaben. Die App ist ihr Arbeitswerkzeug und erklärt sich nicht selbst.
- **Portfolio-Besucher** (Recruiter, technische Interviewer): sehen das Projekt über die statische Demo-Seite. Sie sehen die Startseite, die erklärt und zusammenfasst. Die Arbeitsseiten erklären nichts.

## Product Purpose

Ein Agent bearbeitet Support-Tickets von Handwerksbetrieben, die die SaaS der Firma im Abo nutzen. Er ordnet ein, recherchiert in mehreren Systemen (Tickets, CRM, Abrechnung, Produkt-Admin, Wissensquelle), entwirft eine Antwort und schlägt Aktionen vor. Kritische Aktionen (Geld, E-Mail nach außen, Löschung) führt nur der feste Ausführungsschritt nach einer Freigabe durch einen Menschen aus. Erfolg heißt: Die Qualität ist gemessen (Testset, Sollverhalten, harte Regeln), und jeder Durchlauf ist mit Kosten und Latenz nachvollziehbar.

## Positioning

Der Agent schlägt nur vor und führt nie selbst aus. Die Sicherheitsgrenzen liegen im Code und nicht im Prompt. Nachgewiesen wird das mit Messungen statt mit einer überzeugenden Vorführung.

## Operating Context

- Startseite beim Start der Software, drei Bänder: Hero (ein Satz, was der Agent tut, Ablauf Einordnung → Recherche → Antwortentwurf → Freigabe → Ausführung mit hervorgehobenem autonomem Abschnitt und Mensch bei der Freigabe, Knopf „Beispielticket einspielen“ mit einem Übungsticket), Arbeitsüberblick live (wartet auf Freigabe, übergeben, ausgeführt heute, Verstöße, Durchschnitt von Latenz, Tokens und hypothetischen Kosten, jede Kachel führt zur gefilterten Ticketliste), Messergebnisse des letzten Eval-Laufs mit Link zum Report.
- Ticketliste → Freigabe-Seite pro Ticket: Ticket, bearbeitbarer Antwortentwurf, Aktionsvorschläge mit Einzelfreigabe, Link zum Trace im Aspire-Dashboard.
- Durchläufe laufen im Hintergrund. Der Status ist: läuft, wartet auf Freigabe, ausgeführt oder übergeben.
- Markierungen bei Verdacht auf eingeschleuste Anweisungen und protokollierte Verstöße müssen bei der Freigabe sichtbar sein.
- Die statische Demo-Seite ist die Startseite, erzeugt aus gespeicherten Protokollen, ohne Knopf zum Einspielen, ergänzt um drei ausgewählte Fälle als Zeitleiste und einen Nachbau der Freigabe ohne Funktion. Sie entsteht als letzter Schritt des Projekts.

## Capabilities and Constraints

- Fachbegriffe gemäß [GLOSSARY.md](GLOSSARY.md). Architekturentscheidungen in [docs/adr/](docs/adr/).
- Läuft lokal mit Ollama und einer Grafikkarte. Die Website zeigt nur die Aufzeichnung.
- Bedienoberfläche und Startseiten-Texte zweisprachig (Deutsch und Englisch, umschaltbar). Tickets, Antwortentwürfe und Protokoll-Inhalte bleiben auf Deutsch.

## Brand Commitments

- Anmutung clean und modern in Richtung Microsoft Dynamics / Fluent 2, vom Nutzer als Referenz festgelegt.
- Fiktive Firma: Brennholz Software GmbH. Ein Logo gibt es nicht.

## Evidence on Hand

Noch keine. Kennzahlen, Durchläufe und Screenshots entstehen erst durch echte Läufe und dürfen nicht erfunden werden.

## Product Principles

1. Der Mensch entscheidet über jede kritische Aktion, und die Oberfläche macht diese Entscheidung schnell und eindeutig.
2. Jede Aussage des Agenten ist nachprüfbar: Quellen, Tool-Aufrufe, Tokens und Latenz sind einen Klick entfernt.
3. Warnungen (Injection-Verdacht, Verstoß, Übergabe) sind nicht zu übersehen.
4. Arbeitswerkzeug vor Vorführung: Erklärungen stehen auf der Startseite (und damit auf der Demo-Seite). Ticketliste und Freigabe bleiben frei davon.

## Accessibility & Inclusion

Keine produktspezifische Anforderung festgelegt. Es gilt der übliche Mindeststandard.
