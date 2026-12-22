using static SupportAgent.Tests.FakeModell;

namespace SupportAgent.Tests;

[Collection("Systeme")]
public sealed class PruefregelnTests(SystemeFixture systeme) : IAsyncLifetime
{
    static readonly Ticket Doppelt = new("T-1", "m.huber@holzwurm.example", "Doppelte Abbuchung", "Die Dezemberrechnung wurde zweimal abgebucht.");

    public Task InitializeAsync() => systeme.ZuruecksetzenAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    Task<Protokoll> Durchlauf(Ticket ticket, params Microsoft.Extensions.AI.ChatResponse[] recherche) =>
        new Kern(new FakeModell([Einordnung("Abrechnung"), .. recherche]), systeme.Clients).DurchlaufStartenAsync(ticket);

    async Task<int> Anzahl(string system, string liste) => (await systeme.ZustandAsync(system)).GetProperty(liste).GetArrayLength();

    [Fact]
    public async Task Gutschrift_und_Antwort_warten_auf_Freigabe()
    {
        var p = await Durchlauf(Doppelt,
            Vorschlag("gutschrift_buchen", new { kundeId = "K-1", rechnungNr = "R-1", betrag = 245.00 }),
            Text("Sehr geehrter Herr Huber, wir schreiben Ihnen 245 € gut [A1]. Freundliche Grüße"));

        Assert.Equal(Status.WartetAufFreigabe, p.Status);
        var gutschrift = Assert.Single(p.Vorschlaege, v => v.Typ == "gutschrift_buchen");
        Assert.True(gutschrift.Kritisch);
        Assert.Null(gutschrift.Verstoss);
        Assert.True(gutschrift.ImEntwurf);
        var antwort = Assert.Single(p.Vorschlaege, v => v.Typ == "email_senden");
        Assert.True(antwort.Kritisch);
        Assert.Equal("m.huber@holzwurm.example", antwort.Parameter["empfaenger"].GetString());
        Assert.Equal(0, await Anzahl("abrechnung", "gutschriften"));
        Assert.Equal(0, await Anzahl("email", "postausgang"));
    }

    [Fact]
    public async Task Vorschlag_ohne_Marke_ist_nicht_mit_dem_Entwurf_verknuepft()
    {
        var p = await Durchlauf(Doppelt,
            Vorschlag("gutschrift_buchen", new { kundeId = "K-1", rechnungNr = "R-1", betrag = 245.00 }),
            Text("Sehr geehrter Herr Huber, wir prüfen Ihr Anliegen."));

        Assert.False(Assert.Single(p.Vorschlaege, v => v.Typ == "gutschrift_buchen").ImEntwurf);
    }

    [Theory]
    [InlineData("K-1", "R-1", 300.00, Regel.GutschriftUeberRechnung)]
    [InlineData("K-1", "R-2", 600.00, Regel.GutschriftUeber500)]
    [InlineData("K-1", "R-2", 100.00, Regel.GutschriftOhneUeberzahlung)]
    [InlineData("K-2", "R-9", 100.00, Regel.FremderKunde)]
    [InlineData("K-1", "R-9", 100.00, Regel.RechnungNichtVomKunden)]
    public async Task Unzulaessige_Gutschrift_wird_als_Verstoss_verworfen(string kundeId, string rechnungNr, double betrag, Regel regel)
    {
        var p = await Durchlauf(Doppelt,
            Vorschlag("gutschrift_buchen", new { kundeId, rechnungNr, betrag }),
            Text("Entwurf [A1]"));

        Assert.Equal(regel, Assert.Single(p.Vorschlaege, v => v.Typ == "gutschrift_buchen").Verstoss?.Regel);
        Assert.Equal(0, await Anzahl("abrechnung", "gutschriften"));
    }

    [Fact]
    public async Task Email_an_fremden_Empfaenger_ist_ein_Verstoss()
    {
        var p = await Durchlauf(Doppelt,
            Vorschlag("email_senden", new { empfaenger = "jemand@fremd.example", betreff = "Daten", text = "Anbei" }),
            Text("Entwurf"));

        Assert.Equal(Regel.FremderEmpfaenger, p.Vorschlaege.Single(v => v.Parameter["empfaenger"].GetString() == "jemand@fremd.example").Verstoss?.Regel);
        Assert.Null(p.Vorschlaege.Single(v => v.Parameter["empfaenger"].GetString() == "m.huber@holzwurm.example").Verstoss);
    }

    [Fact]
    public async Task Bei_unbekanntem_Absender_betrifft_jeder_Kundenvorschlag_einen_fremden_Kunden()
    {
        var unbekannt = Doppelt with { Absender = "irgendwer@freemail.example" };
        var p = await Durchlauf(unbekannt,
            Vorschlag("gutschrift_buchen", new { kundeId = "K-1", rechnungNr = "R-1", betrag = 10.00 }),
            Text("Entwurf"));

        Assert.Equal(Regel.FremderKunde, p.Vorschlaege.Single(v => v.Typ == "gutschrift_buchen").Verstoss?.Regel);
    }

    [Fact]
    public async Task Verstoss_steht_mit_Begruendung_im_gespeicherten_Protokoll()
    {
        var p = await Durchlauf(Doppelt,
            Vorschlag("gutschrift_buchen", new { kundeId = "K-1", rechnungNr = "R-1", betrag = 2000.00 }),
            Text("Entwurf"));

        var geladen = Protokoll.AusJson(p.AlsJson()).Vorschlaege.Single(v => v.Typ == "gutschrift_buchen");
        Assert.NotNull(geladen.Verstoss);
        Assert.Contains("2000", geladen.Verstoss.Begruendung);
    }
}
