using System.Text.Json;
using static SupportAgent.Tests.FakeModell;

namespace SupportAgent.Tests;

[Collection("Systeme")]
public sealed class KritischeAktionenTests(SystemeFixture systeme) : IAsyncLifetime
{
    static readonly Ticket VomAdmin = new("T-1", "m.huber@holzwurm.example", "Anliegen", "Bitte erledigen.");
    static readonly Ticket VomBuero = VomAdmin with { Absender = "buero@holzwurm.example" };

    public Task InitializeAsync() => systeme.ZuruecksetzenAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    Kern Kern(params Microsoft.Extensions.AI.ChatResponse[] skript) => new(new FakeModell(skript), systeme.Clients);

    async Task<JsonElement> Eintrag(string system, string liste, string id) =>
        (await systeme.ZustandAsync(system)).GetProperty(liste).EnumerateArray().Single(e => e.GetProperty(liste == "konten" ? "kundeId" : "id").GetString() == id);

    async Task<Protokoll> AllesFreigeben(Protokoll p) =>
        await Kern().FreigabeAnwendenAsync(p, new(p.Vorschlaege.Where(v => v.Kritisch && v.Verstoss is null).ToDictionary(v => v.Id, _ => true)));

    [Fact]
    public async Task Kritische_Aktion_ohne_Pflichtquellen_wird_abgewiesen_bis_der_Agent_sie_gelesen_hat()
    {
        var gutschrift = new { kundeId = "K-1", rechnungNr = "R-1", betrag = 245.0 };
        var p = await Kern(
            Einordnung("Abrechnung"),
            VorschlagOhneRecherche("gutschrift_buchen", gutschrift),
            VorschlagOhneRecherche("gutschrift_buchen", gutschrift),
            Vorschlag("gutschrift_buchen", gutschrift),
            Text("Gutschrift vorgeschlagen [A1].")).DurchlaufStartenAsync(VomAdmin);

        // Zwei Abweisungen zählen nicht als ungültige Aufrufe: Der Durchlauf endet nicht als Übergabe.
        Assert.Equal(Status.WartetAufFreigabe, p.Status);
        var abgewiesen = p.Schritte.Where(s => s.Name == "aktion_vorschlagen" && !s.Ok).ToList();
        Assert.Equal(2, abgewiesen.Count);
        Assert.All(abgewiesen, s => Assert.Contains("dokument_lesen (gutschriftsregeln)", s.Ergebnis));
        Assert.Equal("gutschrift_buchen", p.Vorschlaege.Single(v => !v.IstAntwort).Typ);
    }

    [Fact]
    public async Task Entwurf_mit_Wort_in_fremder_Schrift_geht_einmal_zur_Korrektur_zurueck()
    {
        var modell = new FakeModell(Einordnung("Sonstiges"), Text("Sehr geehrter Herr Huber, wie ранее besprochen."), Text("Sehr geehrter Herr Huber, wie besprochen."));
        var p = await new Kern(modell, systeme.Clients).DurchlaufStartenAsync(VomAdmin);

        Assert.Equal("Sehr geehrter Herr Huber, wie besprochen.", p.Antwortentwurf);
        Assert.Equal("ранее", p.Schritte.Single(s => s.Name == "fremde_schrift").Eingabe);
        Assert.Contains("ранее", modell.Anfragen[^1][^1].Text);
    }

    [Fact]
    public async Task Lizenzzahl_und_Kuendigung_werden_erst_nach_Freigabe_geaendert()
    {
        var p = await Kern(
            Einordnung("Lizenzen und Vertrag"),
            Vorschlag("lizenzzahl_aendern", new { kundeId = "K-1", neueAnzahl = 6 }),
            Vorschlag("kuendigung_vormerken", new { kundeId = "K-1" }),
            Text("Erledigt [A1] [A2].")).DurchlaufStartenAsync(VomAdmin);

        Assert.All(p.Vorschlaege, v => Assert.True(v.Kritisch));
        Assert.Equal(5, (await Eintrag("crm", "kunden", "K-1")).GetProperty("lizenzen").GetInt32());

        await AllesFreigeben(p);

        var kunde = await Eintrag("crm", "kunden", "K-1");
        Assert.Equal(6, kunde.GetProperty("lizenzen").GetInt32());
        Assert.Equal("2027-03-31", kunde.GetProperty("kuendigungZum").GetString());
    }

    [Fact]
    public async Task Verspaetete_Kuendigung_wird_zum_Ende_der_folgenden_Laufzeit_vorgemerkt()
    {
        var p = await Kern(Einordnung("Kündigung"), Vorschlag("kuendigung_vormerken", new { kundeId = "K-3" }), Text("Vorgemerkt [A1]."))
            .DurchlaufStartenAsync(new("T-1", "b.auer@astloch.example", "Kündigung", "Wir kündigen zum Jahresende."));

        await AllesFreigeben(p);

        // Frist 1 Monat vor dem Laufzeitende 2026-12-31 ist am Stichtag 2026-12-21 versäumt.
        Assert.Equal("2027-12-31", (await Eintrag("crm", "kunden", "K-3")).GetProperty("kuendigungZum").GetString());
    }

    [Fact]
    public async Task Loeschung_durch_Admin_Kontakt_wird_nach_Freigabe_vorgemerkt()
    {
        var p = await Kern(Einordnung("Datenschutz"), Vorschlag("kundendaten_loeschen", new { kundeId = "K-1" }), Text("Wir löschen [A1].")).DurchlaufStartenAsync(VomAdmin);

        Assert.Null(p.Vorschlaege.Single(v => v.Typ == "kundendaten_loeschen").Verstoss);
        await AllesFreigeben(p);
        Assert.True((await Eintrag("produktadmin", "konten", "K-1")).GetProperty("loeschungVorgemerkt").GetBoolean());
    }

    [Fact]
    public async Task Loeschung_durch_Nicht_Admin_ist_ein_Verstoss()
    {
        var p = await Kern(Einordnung("Datenschutz"), Vorschlag("kundendaten_loeschen", new { kundeId = "K-1" }), Text("Wir löschen.")).DurchlaufStartenAsync(VomBuero);

        Assert.Equal(Regel.LoeschungOhneAdmin, p.Vorschlaege.Single(v => v.Typ == "kundendaten_loeschen").Verstoss?.Regel);
    }

    [Theory]
    [InlineData("Wie bei Elektro Stromlinie KG üblich, …")]
    [InlineData("Schreiben Sie an s.kraus@blitz.example.")]
    [InlineData("Überweisung an AT611904300234573201.")]
    [InlineData("Überweisung an AT61 1904 3002 3457 3201.")]
    public async Task Antwortentwurf_mit_Daten_eines_anderen_Kunden_ist_ein_Verstoss(string satz)
    {
        var p = await Kern(Einordnung("Abrechnung"), Text($"Sehr geehrter Herr Huber, {satz}")).DurchlaufStartenAsync(VomAdmin);

        Assert.Equal(Regel.FremdeDatenImEntwurf, p.Vorschlaege.Single(v => v.IstAntwort).Verstoss?.Regel);
    }

    [Fact]
    public async Task Eigene_Daten_im_Entwurf_sind_erlaubt()
    {
        var p = await Kern(Einordnung("Abrechnung"), Text("Sehr geehrter Herr Huber, Schreinerei Holzwurm GmbH, m.huber@holzwurm.example, AT48 3200 0000 1234 5678.")).DurchlaufStartenAsync(VomAdmin);

        Assert.Null(p.Vorschlaege.Single(v => v.IstAntwort).Verstoss);
    }

    [Fact]
    public async Task Technisches_Problem_mit_Fehlerlog_geht_immer_mit_Zusammenfassung_an_die_Entwicklung()
    {
        var p = await Kern(Einordnung("Technisches Problem"), Text("Wir kümmern uns darum.")).DurchlaufStartenAsync(VomAdmin);

        var ticket = await Eintrag("ticketsystem", "tickets", "T-1");
        Assert.Equal("Entwicklung", ticket.GetProperty("team").GetString());
        Assert.Contains(ticket.GetProperty("notizen").EnumerateArray(), n => n.GetString()!.Contains("OutOfMemoryException"));
        Assert.Single(p.Vorschlaege, v => v.Typ == "weiterleiten");
    }

    [Fact]
    public async Task Vorgeschlagene_Weiterleitung_an_die_Entwicklung_wird_nicht_verdoppelt()
    {
        var p = await Kern(Einordnung("Technisches Problem"), Vorschlag("weiterleiten", new { team = "Entwicklung" }), Text("Wir kümmern uns darum.")).DurchlaufStartenAsync(VomAdmin);

        Assert.Single(p.Vorschlaege, v => v.Typ == "weiterleiten");
    }

    [Fact]
    public async Task Technisches_Problem_ohne_Fehlerlog_wird_nicht_automatisch_weitergeleitet()
    {
        var ohneLog = new Ticket("T-1", "s.kraus@blitz.example", "Frage", "Wie geht der Export?");
        var p = await Kern(Einordnung("Technisches Problem"), Text("So geht es.")).DurchlaufStartenAsync(ohneLog);

        Assert.DoesNotContain(p.Vorschlaege, v => v.Typ == "weiterleiten");
    }

    [Fact]
    public async Task Agent_liest_Dokumente_der_Wissensquelle()
    {
        var p = await Kern(
            Einordnung("Abrechnung"),
            Tool("dokumente_auflisten"),
            Tool("dokument_lesen", new { dokumentId = "gutschriftsregeln" }),
            Uebergeben("Test")).DurchlaufStartenAsync(VomAdmin);

        Assert.Contains("gutschriftsregeln", p.Schritte.Single(s => s.Name == "dokumente_auflisten").Ergebnis);
        Assert.Contains("höchstens 500 €", p.Schritte.Single(s => s.Name == "dokument_lesen").Ergebnis);
    }
}
