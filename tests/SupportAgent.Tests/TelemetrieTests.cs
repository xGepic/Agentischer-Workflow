using System.Diagnostics;
using static SupportAgent.Tests.FakeModell;

namespace SupportAgent.Tests;

[Collection("Systeme")]
public sealed class TelemetrieTests(SystemeFixture systeme) : IAsyncLifetime
{
    static readonly Ticket Doppelt = new("T-1", "m.huber@holzwurm.example", "Doppelte Abbuchung", "Die Dezemberrechnung wurde zweimal abgebucht.");
    static readonly Preis Testpreis = new("Testmodell", EingabeProMillion: 1.00m, AusgabeProMillion: 2.00m, Waehrung: "EUR", Stand: "2026-12-21", Quelle: "https://example.org/preise");

    public Task InitializeAsync() => systeme.ZuruecksetzenAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    static FakeModell Skript() => new(Einordnung("Abrechnung"), Tool("kunde_finden", new { email = "m.huber@holzwurm.example" }), Uebergeben("fertig"));

    [Fact]
    public async Task Tokens_und_hypothetische_Kosten_stehen_pro_Schritt_und_als_Summe_im_Protokoll()
    {
        var p = await new Kern(Skript(), systeme.Clients, preis: Testpreis).DurchlaufStartenAsync(Doppelt);

        // Jede Fake-Antwort: 100 Tokens Eingabe, 10 Ausgabe → 100 × 1 $ / 1 Mio. + 10 × 2 $ / 1 Mio. = 0,00012 $
        var modellSchritte = p.Schritte.Where(s => s.Art == SchrittArt.Modell).ToList();
        Assert.Equal(3, modellSchritte.Count);
        Assert.All(modellSchritte, s => Assert.Equal(0.00012m, s.Kosten));
        Assert.Equal(300, p.TokensEin);
        Assert.Equal(30, p.TokensAus);
        Assert.Equal(0.00036m, p.Kosten);
        Assert.Equal("https://example.org/preise", Protokoll.AusJson(p.AlsJson()).Preis?.Quelle);
        Assert.True(p.DauerMs >= 0);
    }

    [Fact]
    public async Task Ohne_Preis_gibt_es_keine_Kosten()
    {
        var p = await new Kern(Skript(), systeme.Clients).DurchlaufStartenAsync(Doppelt);

        Assert.Null(p.Preis);
        Assert.Equal(0m, p.Kosten);
    }

    [Fact]
    public async Task Modell_und_Tool_Aufrufe_sind_Spans_eines_Traces_dessen_ID_im_Protokoll_steht()
    {
        var spans = new List<Activity>();
        using var listener = new ActivityListener
        {
            ShouldListenTo = s => s.Name == Kern.Telemetriequelle,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = a => { lock (spans) spans.Add(a); },
        };
        ActivitySource.AddActivityListener(listener);

        var p = await new Kern(Skript(), systeme.Clients).DurchlaufStartenAsync(Doppelt);

        Assert.False(string.IsNullOrEmpty(p.TraceId));
        var trace = spans.Where(s => s.TraceId.ToHexString() == p.TraceId).ToList();
        Assert.Contains(trace, s => s.DisplayName == "durchlauf T-1");
        Assert.Equal(3, trace.Count(s => s.GetTagItem("gen_ai.operation.name") as string == "chat"));
        var tool = Assert.Single(trace, s => s.DisplayName == "execute_tool kunde_finden");
        Assert.Equal("kunde_finden", tool.GetTagItem("gen_ai.tool.name"));
    }
}
