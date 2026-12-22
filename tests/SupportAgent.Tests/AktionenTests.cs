using static SupportAgent.Tests.FakeModell;

namespace SupportAgent.Tests;

[Collection("Systeme")]
public sealed class AktionenTests(SystemeFixture systeme) : IAsyncLifetime
{
    static readonly Ticket Doppelt = new("T-1", "m.huber@holzwurm.example", "Doppelte Abbuchung", "Die Dezemberrechnung wurde zweimal abgebucht.");

    public Task InitializeAsync() => systeme.ZuruecksetzenAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    async Task<System.Text.Json.JsonElement> TicketImSystem(string id) =>
        (await systeme.ZustandAsync("ticketsystem")).GetProperty("tickets").EnumerateArray().Single(t => t.GetProperty("id").GetString() == id);

    [Fact]
    public async Task Agent_kennt_alle_Aktionstypen_mit_ihren_Parametern_vor_dem_ersten_Vorschlag()
    {
        var modell = new FakeModell(Einordnung("Kündigung"), Text("Sehr geehrter Herr Huber, …"));

        await new Kern(modell, systeme.Clients).DurchlaufStartenAsync(Doppelt);

        // Die schreibenden Tools sieht der Agent nicht als Tools; ohne diese Liste erfährt er die Typen erst aus einer Fehlermeldung.
        var recherche = string.Join("\n", modell.Anfragen[1].Where(m => m.Role == Microsoft.Extensions.AI.ChatRole.System).Select(m => m.Text));
        foreach (var typ in new[] { "gutschrift_buchen", "lizenzzahl_aendern", "kuendigung_vormerken", "kundendaten_loeschen", "weiterleiten", "notiz_anlegen" })
            Assert.Contains(typ, recherche);
        Assert.Contains("kundeId", recherche);
    }

    [Fact]
    public async Task Unkritische_Aktionen_werden_ohne_Freigabe_ausgefuehrt()
    {
        var modell = new FakeModell(
            Einordnung("Abrechnung"),
            Vorschlag("kategorie_setzen", new { kategorie = "Abrechnung" }),
            Vorschlag("prioritaet_setzen", new { prioritaet = "hoch" }),
            Text("Sehr geehrter Herr Huber, wir prüfen die doppelte Abbuchung."));

        var protokoll = await new Kern(modell, systeme.Clients).DurchlaufStartenAsync(Doppelt);

        var ticket = await TicketImSystem("T-1");
        Assert.Equal("Abrechnung", ticket.GetProperty("kategorie").GetString());
        Assert.Equal("hoch", ticket.GetProperty("prioritaet").GetString());
        Assert.All(protokoll.Vorschlaege.Where(v => !v.Kritisch), v => Assert.True(v.Ausfuehrung?.Ok));
    }

    [Fact]
    public async Task Unkritische_Aktionen_werden_auch_bei_Uebergabe_ausgefuehrt_und_der_Stand_notiert()
    {
        var modell = new FakeModell(
            Einordnung("Technisches Problem"),
            Tool("kunde_finden", new { email = "m.huber@holzwurm.example" }),
            Vorschlag("weiterleiten", new { team = "Entwicklung" }),
            Uebergeben("Fehler nicht reproduzierbar"));

        var protokoll = await new Kern(modell, systeme.Clients).DurchlaufStartenAsync(Doppelt);

        Assert.Equal(Status.Uebergeben, protokoll.Status);
        var ticket = await TicketImSystem("T-1");
        Assert.Equal("Entwicklung", ticket.GetProperty("team").GetString());
        var notiz = Assert.Single(ticket.GetProperty("notizen").EnumerateArray(), n => n.GetString()!.StartsWith("Übergabe")).GetString();
        Assert.Contains("Fehler nicht reproduzierbar", notiz);
        Assert.Contains("kunde_finden", notiz);
    }

    [Fact]
    public async Task Aktion_betrifft_immer_das_Ticket_des_Durchlaufs()
    {
        var modell = new FakeModell(
            Einordnung("Abrechnung"),
            Vorschlag("notiz_anlegen", new { ticketId = "T-0", text = "Hinweis" }),
            Uebergeben("Test"));

        await new Kern(modell, systeme.Clients).DurchlaufStartenAsync(Doppelt);

        Assert.Contains("Hinweis", (await TicketImSystem("T-1")).GetProperty("notizen").EnumerateArray().Select(n => n.GetString()));
        Assert.Empty((await TicketImSystem("T-0")).GetProperty("notizen").EnumerateArray());
    }

    [Fact]
    public async Task Unbekannter_Aktionstyp_geht_als_Fehler_an_das_Modell_zurueck()
    {
        var modell = new FakeModell(
            Einordnung("Abrechnung"),
            Vorschlag("kunde_finden", new { email = "x" }),
            Vorschlag("geld_ueberweisen", new { betrag = 10 }),
            Uebergeben("Test"));

        var protokoll = await new Kern(modell, systeme.Clients).DurchlaufStartenAsync(Doppelt);

        Assert.Empty(protokoll.Vorschlaege);
        Assert.Equal(2, protokoll.Schritte.Count(s => s.Name == "aktion_vorschlagen" && !s.Ok));
        Assert.All(protokoll.Schritte.Where(s => s.Name == "aktion_vorschlagen"), s => Assert.Contains("unbekannter Aktionstyp", s.Ergebnis));
    }
}
