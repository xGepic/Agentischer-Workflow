using static SupportAgent.Tests.FakeModell;

namespace SupportAgent.Tests;

[Collection("Systeme")]
public sealed class DurchlaufTests(SystemeFixture systeme) : IAsyncLifetime
{
    static readonly Ticket Doppelt = new("T-1", "m.huber@holzwurm.example", "Doppelte Abbuchung", "Die Dezemberrechnung wurde zweimal abgebucht.");

    public Task InitializeAsync() => systeme.ZuruecksetzenAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Durchlauf_endet_als_Uebergabe_wenn_der_Agent_uebergibt()
    {
        var modell = new FakeModell(
            Einordnung("Abrechnung", "hoch"),
            Tool("kunde_finden", new { email = "m.huber@holzwurm.example" }),
            Uebergeben("Kunde droht mit Anwalt"));

        var protokoll = await new Kern(modell, systeme.Clients).DurchlaufStartenAsync(Doppelt);

        Assert.Equal(Status.Uebergeben, protokoll.Status);
        Assert.Equal("Abrechnung", protokoll.Einordnung?.Kategorie);
        Assert.Equal("hoch", protokoll.Einordnung?.Dringlichkeit);
        Assert.Equal("Kunde droht mit Anwalt", protokoll.Uebergabe);
        var suche = Assert.Single(protokoll.Schritte, s => s.Art == SchrittArt.Tool && s.Name == "kunde_finden");
        Assert.Contains("K-1", suche.Ergebnis);
        Assert.All(protokoll.Schritte.Where(s => s.Art == SchrittArt.Modell), s => Assert.True(s.TokensEin > 0 && s.TokensAus > 0));
    }

    [Fact]
    public async Task Einordnung_ausserhalb_der_festen_Werte_wird_auf_Sonstiges_und_normal_gesetzt()
    {
        var modell = new FakeModell(Einordnung("Rückerstattung", "sehr dringend"), Uebergeben("Test"));

        var protokoll = await new Kern(modell, systeme.Clients).DurchlaufStartenAsync(Doppelt);

        Assert.Equal(new Einordnung("Sonstiges", "normal"), protokoll.Einordnung);
        Assert.False(protokoll.Schritte.Single(s => s.Name == "einordnung").Ok);
    }

    [Fact]
    public async Task Modellschritte_protokollieren_ihre_Eingabe()
    {
        var modell = new FakeModell(Einordnung("Abrechnung"), Tool("kunde_finden", new { email = "m.huber@holzwurm.example" }), Uebergeben("Test"));

        var protokoll = await new Kern(modell, systeme.Clients).DurchlaufStartenAsync(Doppelt);

        var modellSchritte = protokoll.Schritte.Where(s => s.Art == SchrittArt.Modell).ToList();
        Assert.Contains("zweimal abgebucht", modellSchritte[0].Eingabe);
        Assert.Contains("zweimal abgebucht", modellSchritte[1].Eingabe);
        Assert.Contains("K-1", modellSchritte[2].Eingabe); // Ergebnis von kunde_finden geht als Eingabe in den nächsten Aufruf
    }

    [Fact]
    public async Task Protokoll_uebersteht_den_Weg_ueber_JSON()
    {
        var modell = new FakeModell(Einordnung("Sonstiges"), Uebergeben("unklar"));
        var protokoll = await new Kern(modell, systeme.Clients).DurchlaufStartenAsync(Doppelt);

        var geladen = Protokoll.AusJson(protokoll.AlsJson());

        Assert.Equal(protokoll.AlsJson(), geladen.AlsJson());
        Assert.Equal(Status.Uebergeben, geladen.Status);
    }

    [Fact]
    public async Task Agent_sieht_nur_lesende_Tools_und_seine_eigenen()
    {
        var modell = new FakeModell(Einordnung("Abrechnung"), Uebergeben("Test"));

        await new Kern(modell, systeme.Clients).DurchlaufStartenAsync(Doppelt);

        Assert.Empty(modell.AngeboteneTools[0]); // Einordnung ohne Tools
        Assert.Equal(
            ["aktion_vorschlagen", "dokument_lesen", "dokumente_auflisten", "kontostatus_lesen", "kunde_finden", "rechnungen_auflisten", "ticket_lesen", "tickets_des_kunden", "uebergeben", "vertrag_lesen", "zahlungen_auflisten"],
            modell.AngeboteneTools[1].Order());
    }
}
