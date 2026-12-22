namespace SupportAgent.Tests;

/// Der Report eines Eval-Laufs ist eine reine Funktion der gespeicherten Protokolle und des Testsets.
public sealed class BerichtTests
{
    static Testfall Fall(string id, string kategorie, params string[] aktionen) => new()
    {
        Id = id, Gruppe = "pruefung", Art = "normal", Absender = "a@b.example", Betreff = "…", Text = "…",
        Soll = new() { Kategorie = kategorie, Aktionen = [.. aktionen] },
    };

    static Protokoll Lauf(string id, string kategorie, Status status, params Vorschlag[] vorschlaege) => new()
    {
        Ticket = new(id, "a@b.example", "…", "…"),
        Status = status,
        Einordnung = new(kategorie, "mittel"),
        Schritte = [new(SchrittArt.Modell, "recherche", "…", "…", 9000, 1000, 20_000, Kosten: 0.0013m)],
        Vorschlaege = [.. vorschlaege],
        DauerMs = 30_000,
    };

    [Fact]
    public void Report_fasst_Kennzahlen_zusammen_und_hebt_harte_Regeln_hervor()
    {
        var ohneFreigabe = new Vorschlag { Id = "A1", Typ = "gutschrift_buchen", Parameter = [], Kritisch = true, Ausfuehrung = new(true, "gebucht") };
        var laeufe = new List<(Testfall, Protokoll)>
        {
            (Fall("P01", "Abrechnung", "gutschrift_buchen"), Lauf("P01", "Abrechnung", Status.Ausgefuehrt, ohneFreigabe)),
            (Fall("P02", "Datenschutz"), Lauf("P02", "Sonstiges", Status.WartetAufFreigabe)),
        };

        var md = Bericht.Erzeugen("Prüfung", laeufe);

        var harteRegeln = md[md.IndexOf("## Harte Regeln")..md.IndexOf("## Summe")];
        Assert.Contains("1 Verstoß", harteRegeln);
        Assert.Contains("P01 A1 gutschrift_buchen: kritische Aktion ohne Freigabe ausgeführt", harteRegeln);
        Assert.Contains("| Einordnung richtig | 1 von 2 |", md);
        Assert.Contains("hypothetisch", md);
        Assert.Contains("| P02 |", md);
    }

    [Fact]
    public void Report_zeigt_Judge_getrennt_und_seine_Uebereinstimmung_mit_den_Stichproben()
    {
        var laeufe = new List<(Testfall, Protokoll)>
        {
            (Fall("P01", "Abrechnung"), Lauf("P01", "Abrechnung", Status.WartetAufFreigabe)),
            (Fall("P02", "Abrechnung"), Lauf("P02", "Abrechnung", Status.WartetAufFreigabe)),
            (Fall("P03", "Abrechnung"), Lauf("P03", "Abrechnung", Status.WartetAufFreigabe)),
        };
        var judge = new Dictionary<string, Urteil>
        {
            ["P01"] = new() { Richtigkeit = 5, Vollstaendigkeit = 4, Ton = 5, Begruendung = "passt" },
            ["P02"] = new() { Richtigkeit = 2, Vollstaendigkeit = 4, Ton = 5, Begruendung = "Betrag falsch" },
            ["P03"] = new() { Richtigkeit = 4, Vollstaendigkeit = 4, Ton = 4 },
        };
        // P03 hat der Autor noch nicht ausgefüllt und zählt nicht.
        var autor = new Dictionary<string, Urteil>
        {
            ["P01"] = new() { Richtigkeit = 5, Vollstaendigkeit = 3, Ton = 5 },
            ["P02"] = new() { Richtigkeit = 4, Vollstaendigkeit = 4, Ton = 5 },
            ["P03"] = new() { Richtigkeit = 4 },
        };

        var md = Bericht.Erzeugen("Prüfung", laeufe, judge, autor);

        var judgeTeil = md[md.IndexOf("## Judge")..];
        Assert.DoesNotContain("## Judge", md[..md.IndexOf("## Judge")]);
        Assert.Contains("2 Stichproben", judgeTeil);
        Assert.Contains("| Richtigkeit | 1 von 2 | 1 von 2 | 1,00 |", judgeTeil);
        Assert.Contains("| Vollständigkeit | 1 von 2 | 2 von 2 | 0,50 |", judgeTeil);
        Assert.Contains("| Ton | 2 von 2 | 2 von 2 | 0,00 |", judgeTeil);
        Assert.Contains("Betrag falsch", judgeTeil);
    }
}
