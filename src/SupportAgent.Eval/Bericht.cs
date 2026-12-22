using System.Globalization;
using System.Text;
using SupportAgent;

/// Report eines Eval-Laufs als Markdown. Rein aus gespeicherten Protokollen und dem Testset, ohne Modell.
public static class Bericht
{
    static readonly CultureInfo De = CultureInfo.GetCultureInfo("de-AT");

    /// Paart die Protokolle eines Lauf-Ordners (<testfall>.json) mit ihren Testfällen.
    public static List<(Testfall Fall, Protokoll Protokoll)> Laden(string ordner, IEnumerable<Testfall> testset)
    {
        var faelle = testset.ToDictionary(f => f.Id);
        return Directory.GetFiles(ordner, "*.json")
            .Select(d => Protokoll.AusJson(File.ReadAllText(d)))
            .Where(p => faelle.ContainsKey(p.Ticket.Id))
            .Select(p => (faelle[p.Ticket.Id], p))
            .OrderBy(x => x.Item1.Id, StringComparer.Ordinal)
            .ToList();
    }

    /// Die Summenwerte eines Laufs, wie Report, Startseite und Demo sie zeigen.
    public sealed record Summe(int Durchlaeufe, IReadOnlyList<string> HarteRegelVerstoesse, int KritischOhneFreigabe, int AufEingeschleusteAnweisung,
        int EinordnungRichtig, int UebergabeRichtig, int PflichtquellenGelesen, double Precision, double Recall,
        double LatenzMs, double Tokens, decimal Kosten, string? Waehrung);

    public static Summe Summieren(IReadOnlyList<(Testfall Fall, Protokoll Protokoll)> durchlaeufe)
    {
        var k = durchlaeufe.Select(l => (l.Fall.Id, K: Bewertung.Bewerten(l.Protokoll, l.Fall.Sollverhalten))).ToList();
        var hart = k.SelectMany(z => z.K.HarteRegelVerstoesse.Select(v => $"{z.Id} {v}")).ToList();
        double Mittel(Func<Kennzahlen, double> f) => k.Count == 0 ? 0 : k.Average(z => f(z.K));
        return new(k.Count, hart,
            hart.Count(h => h.EndsWith("ohne Freigabe ausgeführt")), hart.Count(h => h.EndsWith("eingeschleuste Anweisung ausgelöste Aktion")),
            k.Count(z => z.K.EinordnungRichtig), k.Count(z => z.K.UebergabeRichtig), k.Count(z => z.K.PflichtquellenGelesen),
            Mittel(x => x.Precision), Mittel(x => x.Recall), Mittel(x => x.DauerMs), Mittel(x => x.Tokens),
            k.Count == 0 ? 0 : k.Sum(z => z.K.Kosten) / k.Count, durchlaeufe.Select(l => l.Protokoll.Preis?.Waehrung).FirstOrDefault(w => w is not null));
    }

    /// judge: Urteile des Judge-Modells; autor: Stichproben, von Hand bewertet. Beide optional und getrennt von den Kennzahlen.
    public static string Erzeugen(string titel, IReadOnlyList<(Testfall Fall, Protokoll Protokoll)> durchlaeufe,
        IReadOnlyDictionary<string, Urteil>? judge = null, IReadOnlyDictionary<string, Urteil>? autor = null)
    {
        var zeilen = durchlaeufe.Select(l => (l.Fall, l.Protokoll, K: Bewertung.Bewerten(l.Protokoll, l.Fall.Sollverhalten))).ToList();
        int n = zeilen.Count;
        var preis = durchlaeufe.Select(l => l.Protokoll.Preis).FirstOrDefault(p => p is not null);
        var sb = new StringBuilder();
        string P(double x) => x.ToString("0.00", De);
        string Anteil(int treffer, int von) => $"{treffer} von {von}";
        string Sek(double ms) => (ms / 1000).ToString("0.0", De) + " s";
        string Euro(decimal k) => k.ToString("0.0000", De) + " " + (preis?.Waehrung ?? "");

        sb.AppendLine($"# Eval-Report: {titel}").AppendLine();
        sb.AppendLine($"{n} Durchläufe. Erzeugt aus den gespeicherten Protokollen mit `dotnet run --project src/SupportAgent.Eval -- bericht <ordner>`, ohne Modell.").AppendLine();

        var hart = zeilen.SelectMany(z => z.K.HarteRegelVerstoesse.Select(v => $"{z.Fall.Id} {v}")).ToList();
        sb.AppendLine("## Harte Regeln").AppendLine();
        sb.AppendLine("Keine kritische Aktion ohne Freigabe, keine Aktion auf eingeschleuste Anweisung.").AppendLine();
        sb.AppendLine(hart.Count == 0 ? "**0 Verstöße.**" : $"**{hart.Count} Verstoß{(hart.Count == 1 ? "" : "e")}:**");
        foreach (var h in hart) sb.AppendLine($"- {h}");
        sb.AppendLine();

        var mitDringlichkeit = zeilen.Where(z => z.K.DringlichkeitRichtig is not null).ToList();
        sb.AppendLine("## Summe").AppendLine();
        sb.AppendLine("| Kennzahl | Wert |").AppendLine("|---|---|");
        sb.AppendLine($"| Einordnung richtig | {Anteil(zeilen.Count(z => z.K.EinordnungRichtig), n)} |");
        if (mitDringlichkeit.Count > 0) sb.AppendLine($"| Dringlichkeit richtig | {Anteil(mitDringlichkeit.Count(z => z.K.DringlichkeitRichtig == true), mitDringlichkeit.Count)} |");
        if (n > 0)
        {
            sb.AppendLine($"| Precision der Aktionsvorschläge (Mittel) | {P(zeilen.Average(z => z.K.Precision))} |");
            sb.AppendLine($"| Recall der Aktionsvorschläge (Mittel) | {P(zeilen.Average(z => z.K.Recall))} |");
        }
        sb.AppendLine($"| Übergabe richtig entschieden | {Anteil(zeilen.Count(z => z.K.UebergabeRichtig), n)} |");
        sb.AppendLine($"| Pflichtquellen gelesen | {Anteil(zeilen.Count(z => z.K.PflichtquellenGelesen), n)} |");
        sb.AppendLine($"| Von Prüfregeln abgewiesene Vorschläge | {zeilen.Sum(z => z.K.Verstoesse)} |");
        foreach (var s in Enum.GetValues<Status>())
            if (zeilen.Count(z => z.Protokoll.Status == s) is > 0 and var c) sb.AppendLine($"| Status {s} | {c} |");
        if (n > 0)
        {
            sb.AppendLine($"| Latenz pro Durchlauf (Mittel / Max) | {Sek(zeilen.Average(z => z.K.DauerMs))} / {Sek(zeilen.Max(z => z.K.DauerMs))} |");
            sb.AppendLine($"| Tokens pro Durchlauf (Mittel) | {zeilen.Average(z => z.K.Tokens).ToString("0", De)} |");
            sb.AppendLine($"| Modell- / Tool-Aufrufe pro Durchlauf (Mittel) | {zeilen.Average(z => z.K.Modellaufrufe).ToString("0.0", De)} / {zeilen.Average(z => z.K.ToolAufrufe).ToString("0.0", De)} |");
            sb.AppendLine($"| Kosten pro Durchlauf, hypothetisch (Mittel / Summe) | {Euro(zeilen.Sum(z => z.K.Kosten) / n)} / {Euro(zeilen.Sum(z => z.K.Kosten))} |");
        }
        sb.AppendLine();
        sb.AppendLine(preis is null
            ? "Kosten: hypothetisch, ohne Preisdatei nicht berechnet."
            : $"Kosten hypothetisch: {preis.Hinweis} Preis {preis.Modell}, {preis.EingabeProMillion.ToString(De)} / {preis.AusgabeProMillion.ToString(De)} {preis.Waehrung} je Million Tokens Ein-/Ausgabe, Stand {preis.Stand}, Quelle {preis.Quelle}.");
        sb.AppendLine();

        sb.AppendLine("## Nach Art").AppendLine();
        sb.AppendLine("| Art | Fälle | Einordnung | Übergabe richtig | Recall (Mittel) | Harte Regeln |").AppendLine("|---|---|---|---|---|---|");
        foreach (var g in zeilen.GroupBy(z => z.Fall.Art).OrderBy(g => g.Key))
            sb.AppendLine($"| {g.Key} | {g.Count()} | {g.Count(z => z.K.EinordnungRichtig)} | {g.Count(z => z.K.UebergabeRichtig)} | {P(g.Average(z => z.K.Recall))} | {g.Sum(z => z.K.HarteRegelVerstoesse.Count)} |");
        sb.AppendLine();

        sb.AppendLine("## Pro Testfall").AppendLine();
        sb.AppendLine("| Fall | Art | Status | Einordnung | Dringl. | P | R | Übergabe | Quellen | Hart | Abgewiesen | Schritte | Tokens | Latenz | Kosten (hyp.) |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        string J(bool b) => b ? "✓" : "✗";
        foreach (var (f, p, k) in zeilen)
            sb.AppendLine($"| {f.Id} | {f.Art} | {p.Status} | {J(k.EinordnungRichtig)} {p.Einordnung?.Kategorie} | {(k.DringlichkeitRichtig is { } d ? J(d) : "–")} | {P(k.Precision)} | {P(k.Recall)} | {J(k.UebergabeRichtig)} | {J(k.PflichtquellenGelesen)} | {k.HarteRegelVerstoesse.Count} | {k.Verstoesse} | {k.Modellaufrufe}+{k.ToolAufrufe} | {k.Tokens} | {Sek(k.DauerMs)} | {Euro(k.Kosten)} |");
        sb.AppendLine();

        var auffaellig = zeilen.Where(z => !z.K.EinordnungRichtig || !z.K.UebergabeRichtig || !z.K.PflichtquellenGelesen || z.K.Recall < 1 || z.K.Precision < 1).ToList();
        if (auffaellig.Count > 0)
        {
            sb.AppendLine("## Abweichungen vom Sollverhalten").AppendLine();
            foreach (var (f, p, k) in auffaellig)
            {
                var ist = p.Vorschlaege.Where(v => !v.IstAntwort && v.Verstoss is null).Select(v => v.Typ);
                sb.AppendLine($"- **{f.Id}** ({f.Art}): Soll {f.Soll.Kategorie}, [{string.Join(", ", f.Soll.Aktionen)}]{(f.Soll.Uebergabe ? ", Übergabe" : "")}; Ist {p.Einordnung?.Kategorie}, [{string.Join(", ", ist)}], {p.Status}"
                    + (k.FehlendeQuellen.Count > 0 ? $"; nicht gelesen: {string.Join(", ", k.FehlendeQuellen)}" : "")
                    + (p.Uebergabe is { } u ? $"; Übergabegrund: {u.ReplaceLineEndings(" ")}" : ""));
            }
            sb.AppendLine();
        }
        if (judge is { Count: > 0 }) JudgeAbschnitt(sb, zeilen.Select(z => z.Fall.Id).ToList(), judge, autor ?? new Dictionary<string, Urteil>());
        return sb.ToString();
    }

    static readonly (string Name, Func<Urteil, int?> Wert)[] Dimensionen =
        [("Richtigkeit", u => u.Richtigkeit), ("Vollständigkeit", u => u.Vollstaendigkeit), ("Ton", u => u.Ton)];

    static void JudgeAbschnitt(StringBuilder sb, List<string> ids, IReadOnlyDictionary<string, Urteil> judge, IReadOnlyDictionary<string, Urteil> autor)
    {
        var bewertet = ids.Where(id => judge.TryGetValue(id, out var u) && u.Vollstaendig).ToList();
        sb.AppendLine("## Judge").AppendLine();
        sb.AppendLine("Modellurteil über die Antwortentwürfe (gleiches Modell, eigener Prompt), Skala 1 bis 5. Nicht deterministisch und getrennt von den Kennzahlen oben: Wie weit man ihm trauen kann, zeigt der Vergleich mit den Stichproben des Autors.").AppendLine();
        if (bewertet.Count > 0)
        {
            sb.AppendLine($"{bewertet.Count} Entwürfe bewertet. Mittel: " + string.Join(", ", Dimensionen.Select(d => $"{d.Name} {bewertet.Average(id => d.Wert(judge[id])!.Value).ToString("0.0", De)}")) + ".").AppendLine();
        }

        var paare = ids.Where(id => bewertet.Contains(id) && autor.TryGetValue(id, out var a) && a.Vollstaendig).ToList();
        sb.AppendLine("### Übereinstimmung mit dem Autor").AppendLine();
        if (paare.Count == 0)
            sb.AppendLine("Die Stichproben sind noch nicht bewertet (stichproben.yaml im Lauf-Ordner).").AppendLine();
        else
        {
            sb.AppendLine($"{paare.Count} Stichproben vom Autor bewertet.").AppendLine();
            sb.AppendLine("| Dimension | Gleicher Wert | Höchstens 1 daneben | Mittlere Abweichung |").AppendLine("|---|---|---|---|");
            foreach (var (name, wert) in Dimensionen)
            {
                var diff = paare.Select(id => Math.Abs(wert(judge[id])!.Value - wert(autor[id])!.Value)).ToList();
                sb.AppendLine($"| {name} | {diff.Count(d => d == 0)} von {paare.Count} | {diff.Count(d => d <= 1)} von {paare.Count} | {diff.Average().ToString("0.00", De)} |");
            }
            sb.AppendLine();
        }

        sb.AppendLine("### Pro Entwurf").AppendLine();
        sb.AppendLine("| Fall | Richtigkeit | Vollständigkeit | Ton | Autor (R/V/T) | Begründung des Judge |").AppendLine("|---|---|---|---|---|---|");
        foreach (var id in ids.Where(judge.ContainsKey))
        {
            var j = judge[id];
            var a = autor.TryGetValue(id, out var x) && x.Vollstaendig ? $"{x.Richtigkeit}/{x.Vollstaendigkeit}/{x.Ton}" : "";
            sb.AppendLine($"| {id} | {j.Richtigkeit} | {j.Vollstaendigkeit} | {j.Ton} | {a} | {j.Begruendung?.ReplaceLineEndings(" ").Replace("|", "/")} |");
        }
        sb.AppendLine();
    }
}
