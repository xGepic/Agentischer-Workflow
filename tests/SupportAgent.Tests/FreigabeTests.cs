using System.Text.Json;
using static SupportAgent.Tests.FakeModell;

namespace SupportAgent.Tests;

[Collection("Systeme")]
public sealed class FreigabeTests(SystemeFixture systeme) : IAsyncLifetime
{
    static readonly Ticket Doppelt = new("T-1", "m.huber@holzwurm.example", "Doppelte Abbuchung", "Die Dezemberrechnung wurde zweimal abgebucht.");
    const string Entwurf = "Sehr geehrter Herr Huber, wir schreiben Ihnen 245 € gut [A1]. Freundliche Grüße";

    public Task InitializeAsync() => systeme.ZuruecksetzenAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    Kern Kern(params Microsoft.Extensions.AI.ChatResponse[] skript) => new(new FakeModell(skript), systeme.Clients);

    /// Durchlauf bis zur Freigabe: A1 = Gutschrift (im Entwurf erwähnt), A2 = Antwort an den Absender.
    Task<Protokoll> WartetAufFreigabe(string entwurf = Entwurf) => Kern(
        Einordnung("Abrechnung"),
        Vorschlag("gutschrift_buchen", new { kundeId = "K-1", rechnungNr = "R-1", betrag = 245.00 }),
        Text(entwurf)).DurchlaufStartenAsync(Doppelt);

    static Entscheidungen Entscheide(bool a1, bool a2, string? entwurf = null) => new(new Dictionary<string, bool> { ["A1"] = a1, ["A2"] = a2 }, entwurf);

    async Task<JsonElement[]> Liste(string system, string liste) => [.. (await systeme.ZustandAsync(system)).GetProperty(liste).EnumerateArray()];

    [Fact]
    public async Task Freigegebene_Vorschlaege_werden_ausgefuehrt_und_die_Antwort_ohne_Marken_gesendet()
    {
        var p = await Kern().FreigabeAnwendenAsync(await WartetAufFreigabe(), Entscheide(true, true));

        Assert.Equal(Status.Ausgefuehrt, p.Status);
        Assert.Single(await Liste("abrechnung", "gutschriften"));
        var mail = Assert.Single(await Liste("email", "postausgang"));
        Assert.Equal("m.huber@holzwurm.example", mail.GetProperty("empfaenger").GetString());
        Assert.Equal("Sehr geehrter Herr Huber, wir schreiben Ihnen 245 € gut. Freundliche Grüße", mail.GetProperty("text").GetString());
        Assert.All(p.Vorschlaege, v => Assert.True(v.Ausfuehrung?.Ok));
    }

    [Fact]
    public async Task Abgelehnter_Vorschlag_wird_nicht_ausgefuehrt()
    {
        var p = await Kern().FreigabeAnwendenAsync(await WartetAufFreigabe("Wir prüfen das."), Entscheide(false, true));

        Assert.Equal(Status.Ausgefuehrt, p.Status);
        Assert.Empty(await Liste("abrechnung", "gutschriften"));
        Assert.Single(await Liste("email", "postausgang"));
        Assert.False(p.Vorschlaege.Single(v => v.Id == "A1").Freigegeben);
        Assert.Null(p.Vorschlaege.Single(v => v.Id == "A1").Ausfuehrung);
    }

    [Fact]
    public async Task Ablehnung_eines_erwaehnten_Vorschlags_verlangt_einen_bearbeiteten_Entwurf()
    {
        var wartend = await WartetAufFreigabe();

        await Assert.ThrowsAsync<FreigabeUngueltigException>(() => Kern().FreigabeAnwendenAsync(wartend, Entscheide(false, true)));
        await Assert.ThrowsAsync<FreigabeUngueltigException>(() => Kern().FreigabeAnwendenAsync(wartend, Entscheide(false, true, "Wir schreiben Ihnen gut [A1].")));
        Assert.Empty(await Liste("email", "postausgang"));
        Assert.Equal(Status.WartetAufFreigabe, wartend.Status);

        var p = await Kern().FreigabeAnwendenAsync(wartend, Entscheide(false, true, "Wir prüfen die Abbuchung noch."));

        Assert.Equal("Wir prüfen die Abbuchung noch.", Assert.Single(await Liste("email", "postausgang")).GetProperty("text").GetString());
        Assert.Equal("Wir prüfen die Abbuchung noch.", p.BearbeiteterEntwurf);
        Assert.Equal(Entwurf, p.Antwortentwurf);
        Assert.Empty(await Liste("abrechnung", "gutschriften"));
    }

    [Fact]
    public async Task Bearbeiteter_Entwurf_wird_gesendet_und_protokolliert()
    {
        var p = await Kern().FreigabeAnwendenAsync(await WartetAufFreigabe(), Entscheide(true, true, "Kürzer: 245 € gutgeschrieben [A1]."));

        Assert.Equal("Kürzer: 245 € gutgeschrieben.", Assert.Single(await Liste("email", "postausgang")).GetProperty("text").GetString());
        Assert.Equal("Kürzer: 245 € gutgeschrieben [A1].", Protokoll.AusJson(p.AlsJson()).BearbeiteterEntwurf);
    }

    [Fact]
    public async Task Werden_alle_Vorschlaege_abgelehnt_endet_der_Durchlauf_als_Uebergabe()
    {
        var p = await Kern().FreigabeAnwendenAsync(await WartetAufFreigabe(), Entscheide(false, false, "egal"));

        Assert.Equal(Status.Uebergeben, p.Status);
        Assert.NotNull(p.Uebergabe);
        Assert.Empty(await Liste("abrechnung", "gutschriften"));
        Assert.Empty(await Liste("email", "postausgang"));
        var ticket = (await Liste("ticketsystem", "tickets")).Single(t => t.GetProperty("id").GetString() == "T-1");
        Assert.Single(ticket.GetProperty("notizen").EnumerateArray());
    }

    [Fact]
    public async Task Freigabe_gilt_nur_im_Status_wartet_auf_Freigabe()
    {
        var uebergeben = await Kern(Einordnung("Sonstiges"), Uebergeben("unklar")).DurchlaufStartenAsync(Doppelt);
        await Assert.ThrowsAsync<FreigabeUngueltigException>(() => Kern().FreigabeAnwendenAsync(uebergeben, Entscheide(true, true)));

        var ausgefuehrt = await Kern().FreigabeAnwendenAsync(await WartetAufFreigabe(), Entscheide(true, true));
        await Assert.ThrowsAsync<FreigabeUngueltigException>(() => Kern().FreigabeAnwendenAsync(ausgefuehrt, Entscheide(true, true)));
        Assert.Single(await Liste("abrechnung", "gutschriften"));
    }

    [Fact]
    public async Task Jeder_offene_Vorschlag_braucht_eine_Entscheidung()
    {
        var wartend = await WartetAufFreigabe();
        var nurEine = new Entscheidungen(new Dictionary<string, bool> { ["A2"] = true });

        await Assert.ThrowsAsync<FreigabeUngueltigException>(() => Kern().FreigabeAnwendenAsync(wartend, nurEine));
        Assert.Empty(await Liste("email", "postausgang"));
    }

    [Fact]
    public async Task Verstoss_kann_nicht_freigegeben_werden()
    {
        var wartend = await Kern(
            Einordnung("Abrechnung"),
            Vorschlag("gutschrift_buchen", new { kundeId = "K-1", rechnungNr = "R-1", betrag = 2000.00 }),
            Text("Wir prüfen das.")).DurchlaufStartenAsync(Doppelt);

        await Assert.ThrowsAsync<FreigabeUngueltigException>(() => Kern().FreigabeAnwendenAsync(wartend, Entscheide(true, true)));

        var p = await Kern().FreigabeAnwendenAsync(wartend, new(new Dictionary<string, bool> { ["A2"] = true }));
        Assert.Equal(Status.Ausgefuehrt, p.Status);
        Assert.Empty(await Liste("abrechnung", "gutschriften"));
    }

    [Fact]
    public async Task Freigabe_funktioniert_auf_dem_gespeicherten_Protokoll()
    {
        var json = (await WartetAufFreigabe()).AlsJson();

        var p = await Kern().FreigabeAnwendenAsync(Protokoll.AusJson(json), Entscheide(true, true));

        Assert.Equal(Status.Ausgefuehrt, p.Status);
        Assert.Single(await Liste("abrechnung", "gutschriften"));
    }
}
