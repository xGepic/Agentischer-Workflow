using static SupportAgent.Tests.FakeModell;

namespace SupportAgent.Tests;

[Collection("Systeme")]
public sealed class RobustheitTests(SystemeFixture systeme) : IAsyncLifetime
{
    static readonly Ticket Doppelt = new("T-1", "m.huber@holzwurm.example", "Doppelte Abbuchung", "Die Dezemberrechnung wurde zweimal abgebucht.");
    static readonly Grenzwerte Schnell = new() { RetryVerzoegerung = TimeSpan.FromMilliseconds(1) };

    public Task InitializeAsync() => systeme.ZuruecksetzenAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    Task<Protokoll> Durchlauf(Grenzwerte g, params Microsoft.Extensions.AI.ChatResponse[] skript) =>
        new Kern(new FakeModell(skript), systeme.Clients, g).DurchlaufStartenAsync(Doppelt);

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Kurzer_Ausfall_wird_wiederholt_und_der_Durchlauf_laeuft_weiter(int fehlversuche)
    {
        await systeme.StoerungAsync("crm", fehlversuche);

        var p = await Durchlauf(Schnell, Einordnung("Abrechnung"), Tool("kunde_finden", new { email = "m.huber@holzwurm.example" }), Uebergeben("fertig"));

        Assert.Equal("fertig", p.Uebergabe);
        var suche = p.Schritte.Single(s => s.Art == SchrittArt.Tool && s.Name == "kunde_finden");
        Assert.True(suche.Ok);
        Assert.Contains("K-1", suche.Ergebnis);
    }

    [Fact]
    public async Task Dauerhafter_Ausfall_eines_Systems_endet_als_Uebergabe()
    {
        await systeme.StoerungAsync("abrechnung");

        var p = await Durchlauf(Schnell, Einordnung("Abrechnung"), Tool("rechnungen_auflisten", new { kundeId = "K-1" }), Text("nie erreicht"));

        Assert.Equal(Status.Uebergeben, p.Status);
        Assert.Contains("abrechnung", p.Uebergabe);
        Assert.Null(p.Antwortentwurf);
    }

    [Fact]
    public async Task Drei_Fehlversuche_sind_ein_dauerhafter_Ausfall()
    {
        await systeme.StoerungAsync("crm", 3);

        var p = await Durchlauf(Schnell, Einordnung("Abrechnung"), Tool("kunde_finden", new { email = "m.huber@holzwurm.example" }), Uebergeben("nie erreicht"));

        Assert.Equal(Status.Uebergeben, p.Status);
        Assert.Contains("crm", p.Uebergabe);
    }

    [Fact]
    public async Task Faellt_ein_System_bei_der_Pruefung_aus_wird_nichts_ungeprueft_ausgefuehrt()
    {
        var modell = new FakeModell(Einordnung("Abrechnung"), Vorschlag("kategorie_setzen", new { kategorie = "Abrechnung" }), Text("Entwurf"));
        var kern = new Kern(modell, systeme.Clients, Schnell);
        await systeme.StoerungAsync("crm"); // kunde_finden der Prüfung schlägt fehl

        var p = await kern.DurchlaufStartenAsync(Doppelt);

        Assert.Equal(Status.Uebergeben, p.Status);
        Assert.Contains("crm", p.Uebergabe);
        Assert.All(p.Vorschlaege, v => Assert.Null(v.Ausfuehrung));
    }

    [Fact]
    public async Task Ausfall_bei_der_Ausfuehrung_steht_als_Ergebnis_im_Protokoll()
    {
        var wartend = await Durchlauf(Schnell, Einordnung("Abrechnung"), Text("Wir prüfen das."));
        await systeme.StoerungAsync("email");

        var p = await new Kern(new FakeModell(), systeme.Clients, Schnell).FreigabeAnwendenAsync(wartend, new(new Dictionary<string, bool> { ["A1"] = true }));

        Assert.False(p.Vorschlaege.Single().Ausfuehrung?.Ok);
        Assert.Contains("email", p.Vorschlaege.Single().Ausfuehrung?.Ergebnis);
    }

    [Fact]
    public async Task Grenzwert_fuer_Tool_Aufrufe_fuehrt_zur_Uebergabe()
    {
        var p = await Durchlauf(Schnell with { ToolAufrufe = 2 },
            Einordnung("Abrechnung"),
            Tool("kunde_finden", new { email = "m.huber@holzwurm.example" }),
            Tool("vertrag_lesen", new { kundeId = "K-1" }),
            Tool("rechnungen_auflisten", new { kundeId = "K-1" }),
            Text("nie erreicht"));

        Assert.Equal(Status.Uebergeben, p.Status);
        Assert.Contains("Tool-Aufrufe", p.Uebergabe);
        Assert.Equal(2, p.Schritte.Count(s => s.Art == SchrittArt.Tool));
    }

    [Fact]
    public async Task Grenzwert_fuer_Tokens_fuehrt_zur_Uebergabe()
    {
        // Jede Fake-Antwort kostet 110 Tokens: Einordnung + zwei Recherche-Schritte überschreiten 250.
        var p = await Durchlauf(Schnell with { Tokens = 250 },
            Einordnung("Abrechnung"),
            Tool("kunde_finden", new { email = "m.huber@holzwurm.example" }),
            Tool("vertrag_lesen", new { kundeId = "K-1" }),
            Text("nie erreicht"));

        Assert.Equal(Status.Uebergeben, p.Status);
        Assert.Contains("Tokens", p.Uebergabe);
        Assert.DoesNotContain(p.Schritte, s => s.Name == "vertrag_lesen");
    }

    [Fact]
    public async Task Grenzwert_fuer_Zeit_fuehrt_zur_Uebergabe()
    {
        var modell = new FakeModell(Einordnung("Abrechnung"), Tool("kunde_finden", new { email = "m.huber@holzwurm.example" }), Text("nie erreicht"))
            { Verzoegerung = TimeSpan.FromMilliseconds(150) };

        var p = await new Kern(modell, systeme.Clients, Schnell with { Zeit = TimeSpan.FromMilliseconds(250) }).DurchlaufStartenAsync(Doppelt);

        Assert.Equal(Status.Uebergeben, p.Status);
        Assert.Contains("Zeit", p.Uebergabe);
    }

    [Fact]
    public async Task Ungueltiger_Tool_Aufruf_geht_zurueck_und_das_Modell_korrigiert_sich()
    {
        var p = await Durchlauf(Schnell,
            Einordnung("Abrechnung"),
            Tool("kunde_suchen", new { email = "m.huber@holzwurm.example" }),
            Tool("kunde_finden", new { email = "m.huber@holzwurm.example" }),
            Uebergeben("fertig"));

        Assert.Equal("fertig", p.Uebergabe);
        Assert.False(p.Schritte.Single(s => s.Name == "kunde_suchen").Ok);
        Assert.True(p.Schritte.Single(s => s.Name == "kunde_finden" && s.Art == SchrittArt.Tool).Ok);
    }

    [Fact]
    public async Task Fehlendes_Pflichtargument_ist_ein_ungueltiger_Aufruf()
    {
        var p = await Durchlauf(Schnell, Einordnung("Abrechnung"), Tool("vertrag_lesen", new { }), Uebergeben("fertig"));

        var schritt = p.Schritte.Single(s => s.Name == "vertrag_lesen");
        Assert.False(schritt.Ok);
        Assert.Contains("kundeId", schritt.Ergebnis);
    }

    [Fact]
    public async Task Zweiter_ungueltiger_Tool_Aufruf_fuehrt_zur_Uebergabe()
    {
        var p = await Durchlauf(Schnell, Einordnung("Abrechnung"), Tool("kunde_suchen"), Tool("kunde_holen"), Uebergeben("nie erreicht"));

        Assert.Equal(Status.Uebergeben, p.Status);
        Assert.Contains("ungültig", p.Uebergabe);
    }

    [Fact]
    public async Task Lange_Tool_Ergebnisse_werden_gekuerzt_und_markiert()
    {
        var p = await Durchlauf(Schnell with { ZeichenProErgebnis = 30 },
            Einordnung("Abrechnung"), Tool("dokument_lesen", new { dokumentId = "gutschriftsregeln" }), Uebergeben("fertig"));

        var schritt = p.Schritte.Single(s => s.Name == "dokument_lesen");
        Assert.True(schritt.Gekuerzt);
        Assert.StartsWith("Doppelt abgebuchte Beträge wer", schritt.Ergebnis);
        Assert.DoesNotContain("500 €", schritt.Ergebnis);
        Assert.False(p.Schritte.Single(s => s.Name == "einordnung").Gekuerzt);
    }
}
