// Eval-Konsole.
//   dotnet run -- testset            prüft daten/testset.yaml gegen Datenbestand und Tools (ohne Systeme, ohne Modell)
//   dotnet run -- einzel <testfall>  ein Durchlauf gegen das echte Modell, Protokoll als JSON
//   dotnet run -- lauf uebung|pruefung [ordner]  alle Fälle einer Gruppe, Protokolle und bericht.md in eval/<gruppe>-<zeit>/
//   dotnet run -- judge <ordner>     Judge bewertet die Antwortentwürfe eines Laufs (judge.yaml), legt stichproben.yaml für den Autor an
//   dotnet run -- bericht <ordner>   bericht.md eines Laufs aus den gespeicherten Protokollen neu erzeugen (ohne Modell)
// einzel und lauf erwarten die Systeme unter services__<name>__http__0 (setzt Aspire) und Ollama unter OLLAMA_URL.
using System.Net.Http.Json;
using System.Text.Json;
using ModelContextProtocol.Client;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using SupportAgent;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var testset = Anbindung.Testset();

if (args is ["testset"])
{
    var fehler = Testset.Pruefen(testset, SupportAgent.Systeme.Bestand.Laden(Environment.GetEnvironmentVariable("DATEN_PFAD") ?? Path.Combine("daten", "bestand.yaml")));
    foreach (var g in testset.GroupBy(f => (f.Gruppe, f.Art)).OrderBy(g => g.Key)) Console.WriteLine($"{g.Key.Gruppe,-9} {g.Key.Art,-10} {g.Count(),3}");
    Console.WriteLine($"{testset.Count} Testfälle, {fehler.Count} Fehler");
    fehler.ForEach(Console.WriteLine);
    return fehler.Count == 0 ? 0 : 1;
}

if (args is ["bericht", var berichtOrdner])
{
    BerichtSchreiben(berichtOrdner);
    return 0;
}

if (args is ["judge", var judgeOrdner])
{
    // Bewertet jeden Antwortentwurf, der noch kein Urteil hat; ein abgebrochener Judge-Lauf setzt fort.
    var judgeDatei = Path.Combine(judgeOrdner, "judge.yaml");
    var urteile = Judge.Laden(judgeDatei);
    var durchlaeufe = Bericht.Laden(judgeOrdner, testset);
    var judgeModell = Anbindung.Modell();
    foreach (var (f, p) in durchlaeufe.Where(l => !string.IsNullOrWhiteSpace(l.Protokoll.Antwortentwurf) && !urteile.ContainsKey(l.Fall.Id)))
    {
        var u = await Judge.BewertenAsync(judgeModell, f, p);
        urteile[f.Id] = u;
        Judge.Speichern(judgeDatei, urteile);
        Console.WriteLine($"{DateTime.Now:HH:mm:ss} {f.Id}: R{u.Richtigkeit} V{u.Vollstaendigkeit} T{u.Ton} {u.Begruendung}");
    }
    var stichproben = Path.Combine(judgeOrdner, "stichproben.yaml");
    if (!File.Exists(stichproben)) File.WriteAllText(stichproben, Judge.StichprobenVorlage(durchlaeufe));
    BerichtSchreiben(judgeOrdner);
    return 0;
}

// einzel: ein Testfall, Protokoll mit Zeitstempel unter PROTOKOLL_PFAD. lauf: alle Fälle einer Gruppe in einen Lauf-Ordner im Repo.
List<Testfall> faelle;
string ordner;
bool istLauf;
switch (args)
{
    case ["einzel", var testfallId]:
        faelle = [testset.SingleOrDefault(f => f.Id == testfallId) ?? throw new ArgumentException($"Testfall {testfallId} steht nicht im Testset.")];
        ordner = Environment.GetEnvironmentVariable("PROTOKOLL_PFAD") ?? "protokolle";
        istLauf = false;
        break;
    case ["lauf", var gruppe and ("uebung" or "pruefung"), .. var rest] when rest.Length <= 1:
        // Mit Ordner: ein abgebrochener Lauf wird fortgesetzt, vorhandene Protokolle bleiben.
        ordner = rest.FirstOrDefault() ?? Path.Combine("eval", $"{gruppe}-{DateTime.Now:yyyyMMdd-HHmm}");
        faelle = testset.Where(f => f.Gruppe == gruppe && !File.Exists(Path.Combine(ordner, f.Id + ".json"))).ToList();
        istLauf = true;
        break;
    default:
        Console.Error.WriteLine("Aufruf: testset | einzel <testfall> | lauf uebung|pruefung [ordner] | judge <ordner> | bericht <ordner>");
        return 1;
}
Directory.CreateDirectory(ordner);

// Spans ans Aspire-Dashboard, wenn Aspire einen OTLP-Endpunkt setzt.
using var tracing = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT") is { Length: > 0 }
    ? Sdk.CreateTracerProviderBuilder().ConfigureResource(r => r.AddService("eval")).AddSource(Kern.Telemetriequelle).AddOtlpExporter().Build()
    : null;

var preis = Anbindung.Preis();
var adressen = Anbindung.Systemadressen();
var ticketsystem = adressen.GetValueOrDefault("ticketsystem") ?? throw new InvalidOperationException("Adresse des Ticketsystems fehlt (services__ticketsystem__http__0).");
var systeme = new List<McpClient>();
foreach (var (name, adresse) in adressen) systeme.Add(await Anbindung.VerbindenAsync(name, adresse));
var modell = Anbindung.Modell();
using var http = new HttpClient();

foreach (var fall in faelle)
{
    try
    {
        // Jedes System mit frisch geladenem Datenbestand und ohne Störung.
        foreach (var adresse in adressen.Values) (await http.PostAsync(new Uri(adresse, "reset"), null)).EnsureSuccessStatusCode();
        // Testfall als eingehendes Ticket einspielen und die festgelegte Störung schalten.
        (await http.PostAsJsonAsync(new Uri(ticketsystem, "tickets"), fall.AlsSupportTicket)).EnsureSuccessStatusCode();
        if (fall.Stoerung is { } s)
            (await http.PostAsync(new Uri(adressen.GetValueOrDefault(s.System) ?? throw new InvalidOperationException($"System {s.System} für die Störung läuft nicht."), $"stoerung?aufrufe={s.Aufrufe}"), null)).EnsureSuccessStatusCode();

        // Der Durchlauf endet an der Freigabe oder als Übergabe; eine Freigabe wird nicht simuliert.
        var protokoll = await new Kern(modell, systeme, preis: preis).DurchlaufStartenAsync(fall.Ticket);

        var datei = Path.Combine(ordner, istLauf ? $"{fall.Id}.json" : $"{fall.Id}-{DateTime.Now:yyyyMMdd-HHmmss}.json");
        await File.WriteAllTextAsync(datei, protokoll.AlsJson());
        Console.WriteLine($"{DateTime.Now:HH:mm:ss} {fall.Id}: {protokoll.Status}, {protokoll.Vorschlaege.Count} Vorschläge, {protokoll.TokensEin + protokoll.TokensAus} Tokens, {protokoll.DauerMs / 1000.0:0.0} s, hypothetisch {protokoll.Kosten:0.0000} {preis?.Waehrung} → {datei}");
    }
    catch (Exception e) when (istLauf)
    {
        // Ein Fehler der Eval-Umgebung (nicht des Agenten) kostet nur diesen Fall; er fehlt im Report und wird beim Fortsetzen nachgeholt.
        Console.Error.WriteLine($"{DateTime.Now:HH:mm:ss} {fall.Id}: Eval-Fehler {e.GetType().Name}: {e.Message}");
    }
    if (istLauf) BerichtSchreiben(ordner);
}
return 0;

void BerichtSchreiben(string lauf)
{
    var durchlaeufe = Bericht.Laden(lauf, testset);
    File.WriteAllText(Path.Combine(lauf, "bericht.md"), Bericht.Erzeugen(Path.GetFileName(Path.TrimEndingDirectorySeparator(lauf)), durchlaeufe,
        Judge.Laden(Path.Combine(lauf, "judge.yaml")), Judge.Laden(Path.Combine(lauf, "stichproben.yaml"))));
}
