// Helles oder dunkles Design. Ohne gespeicherte Wahl folgt es dem System (app.css); der Knopf in der
// App-Leiste legt es fest. Gleicher Schlüssel wie die anderen Demos auf stefansimanek.at, damit die Wahl überall gilt.
// Im <head> geladen, damit die Wahl vor dem ersten Zeichnen steht.
(() => {
    const KEY = 'demo-thema';
    const html = document.documentElement;
    try { const t = localStorage.getItem(KEY); if (t === 'hell' || t === 'dunkel') html.dataset.thema = t; } catch { /* kein Speicher: wie das System */ }
    const system = matchMedia('(prefers-color-scheme: dark)');
    const dunkel = () => (html.dataset.thema ?? (system.matches ? 'dunkel' : 'hell')) === 'dunkel';

    document.addEventListener('DOMContentLoaded', () => {
        const knopf = document.getElementById('thema');
        if (!knopf) return;
        const zeige = () => {
            const text = dunkel() ? knopf.dataset.zuHell : knopf.dataset.zuDunkel;
            knopf.setAttribute('aria-label', text);
            knopf.title = text;
        };
        knopf.addEventListener('click', () => {
            html.dataset.thema = dunkel() ? 'hell' : 'dunkel';
            try { localStorage.setItem(KEY, html.dataset.thema); } catch { /* gilt dann nur für diese Seite */ }
            zeige();
        });
        system.addEventListener('change', zeige);
        knopf.hidden = false; // ohne Skript kein Knopf, der nichts tut
        zeige();
    });
})();
