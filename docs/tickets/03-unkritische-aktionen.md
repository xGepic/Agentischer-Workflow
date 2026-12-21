# 03: Unkritische Aktionen werden sofort ausgeführt

**Was gebaut wird:** Der Agent kann über das Tool *Aktion vorschlagen* (Typ, Parameter, Begründung) Aktionen empfehlen. Der Ticketsystem-Mock kommt als MCP-Server dazu: Ticket lesen, Tickets des Kunden, dazu die unkritischen Aktionen Notiz, Kategorie, Priorität und Weiterleitung an ein Team. Diese Aktionen führt der feste Ausführungsschritt des Kerns direkt aus, auch wenn der Durchlauf mit einer Übergabe endet. Der Agent selbst sieht keine schreibenden Tools.

**Blockiert durch:** 02: Tracer Bullet: Durchlauf endet als Übergabe

**Status:** done

- [x] Der Agent sieht im Ticketsystem nur die lesenden Tools
- [x] Unkritische Aktionsvorschläge werden ohne Freigabe ausgeführt, und der Zustand des Mocks zeigt das danach
- [x] Unkritische Aktionen werden auch ausgeführt, wenn der Durchlauf als Übergabe endet
- [x] Bei jeder Übergabe legt der Kern eine Notiz mit dem bisherigen Stand der Recherche am Ticket ab
- [x] Vorschläge, Ausführung und Ergebnis jeder Aktion stehen im Protokoll
- [x] Tests an der Kern-Schnittstelle decken die Sofortausführung und die Ausführung bei einer Übergabe ab
