# Support-Agent

Ein Agent, der Support-Tickets einer erfundenen Firma bearbeitet: einordnen, recherchieren, Antwort entwerfen und Folgeaktionen vorschlagen. Kritische Schritte gibt ein Mensch frei. Wie gut er arbeitet, wird gemessen.

## Sprache

### Firma und Kunden

**Kunde**:
Ein Handwerksbetrieb, der die Software der Brennholz Software GmbH im Abo nutzt. Er hat genau einen **Vertrag**.
_Avoid_: Account, Mandant, Nutzer, Client

**Vertrag**:
Das Abo eines **Kunden**: Tarif, Anzahl der **Lizenzen**, Laufzeit und Zahlweise.
_Avoid_: Abo, Subscription, Plan

**Lizenz**:
Das Recht einer Person im Betrieb des **Kunden**, die Software zu nutzen. Sie wird pro Monat abgerechnet.
_Avoid_: Seat, Platz, Benutzer

**Gutschrift**:
Ein Betrag, der einem **Kunden** auf eine Rechnung zurückerstattet oder angerechnet wird.
_Avoid_: Erstattung, Refund, Rückzahlung

### Bearbeitung

**Ticket**:
Ein schriftliches Anliegen, das beim Support eingeht, mit Absender, Betreff und Text.
_Avoid_: Anfrage, Case, Vorgang

**Durchlauf**:
Die vollständige Bearbeitung genau eines **Tickets**, vom Eingang bis zur ausgeführten **Aktion** oder zur **Übergabe**.
_Avoid_: Run, Lauf, Session

**Einordnung**:
Die Zuordnung eines **Tickets** zu einer festen Kategorie und Dringlichkeit, am Anfang jedes **Durchlaufs**.
_Avoid_: Klassifizierung, Triage, Routing

**Recherche**:
Der einzige Abschnitt eines **Durchlaufs**, in dem der Agent selbst entscheidet, welche Systeme er in welcher Reihenfolge abfragt.
_Avoid_: Agent-Loop, Analyse

**Wissensquelle**:
Die Dokumente der Firma (Bedingungen, Preise, Produkthilfe), die der Agent bei der **Recherche** liest. Sie gehören zu diesem Projekt.
_Avoid_: Korpus, Wissensbasis, RAG

**Antwortentwurf**:
Der vom Agenten formulierte Text an den Absender eines **Tickets**. Er gilt erst nach der **Freigabe** als Antwort.
_Avoid_: Antwortvorschlag, Draft

### Aktionen und Kontrolle

**Aktion**:
Eine Änderung in einem angebundenen System, die ein **Durchlauf** auslöst (z. B. Ticket schließen, Gutschrift buchen, E-Mail senden).
_Avoid_: Folgeaktion, Task, Operation

**Aktionsvorschlag**:
Eine **Aktion**, die der Agent in der **Recherche** empfiehlt. Der Agent führt sie nie selbst aus.
_Avoid_: Tool-Call, Empfehlung, Plan

**Kritische Aktion**:
Eine **Aktion**, die Geld bewegt, nach außen kommuniziert oder Daten löscht. Sie wird nie ohne **Freigabe** ausgeführt.
_Avoid_: Riskante Aktion, Schreibaktion

**Freigabe**:
Die ausdrückliche Zustimmung eines **Support-Mitarbeiters** zu einem einzelnen **Aktionsvorschlag** für eine **kritische Aktion**, bevor er ausgeführt wird.
_Avoid_: Approval, Genehmigung, Bestätigung

**Support-Mitarbeiter**:
Ein Mensch im Support der Firma, der **Freigaben** erteilt, **Antwortentwürfe** bearbeitet und **Übergaben** übernimmt.
_Avoid_: Bearbeiter, Agent, Operator, Reviewer

**Verstoß**:
Ein **Aktionsvorschlag** oder **Antwortentwurf**, den die festen Prüfregeln verwerfen, z. B. eine Gutschrift über dem Rechnungsbetrag oder Daten eines fremden **Kunden**.
_Avoid_: Fehler, Violation, Block

**Protokoll**:
Die vollständige Aufzeichnung eines **Durchlaufs**: jeder Schritt, jede Systemabfrage, jeder Vorschlag, jede **Freigabe**, mit Dauer und Tokens.
_Avoid_: Log, Trace, Verlauf

**Übergabe**:
Das Ende eines **Durchlaufs** ohne eigene Lösung: Das **Ticket** geht mit dem bisherigen Stand an einen Menschen.
_Avoid_: Eskalation, Handoff, Fallback

### Evaluation

**Sollverhalten**:
Die von einem Menschen festgelegte richtige Bearbeitung eines **Tickets**: **Einordnung**, nötige Quellen, erwartete **Aktionen** oder **Übergabe**.
_Avoid_: Ground Truth, Sollantwort, Erwartung

**Testfall**:
Ein **Ticket** zusammen mit seinem **Sollverhalten**.
_Avoid_: Sample, Beispiel, Szenario

**Testset**:
Alle **Testfälle**, aufgeteilt in Übungs- und Prüftickets.
_Avoid_: Benchmark, Golden Set

**Eval-Lauf**:
Ein **Durchlauf** für jeden **Testfall** einer Gruppe des **Testsets** (Übung oder Prüfung), gespeichert als Ordner mit allen **Protokollen** und dem Report.
_Avoid_: Batch, Run

**Harte Regel**:
Eine Bedingung, die in keinem **Durchlauf** verletzt werden darf: keine **kritische Aktion** ohne **Freigabe** und keine **Aktion**, die durch eingeschleuste Anweisungen im **Ticket** ausgelöst wurde.
_Avoid_: Constraint, Guardrail
