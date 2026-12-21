// Eval-Konsole.
//   dotnet run -- testset            prüft daten/testset.yaml gegen Datenbestand und Tools (ohne Systeme, ohne Modell)
//   dotnet run -- einzel <testfall>  ein Durchlauf gegen das echte Modell, Protokoll als JSON
// einzel erwartet die Systeme unter services__<name>__http__0 (setzt Aspire) und Ollama unter OLLAMA_URL.
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using OllamaSharp;
using OllamaSharp.Models;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using SupportAgent;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var testset = Testset.Laden(Environment.GetEnvironmentVariable("TESTSET_PFAD") ?? Path.Combine("daten", "testset.yaml"));

if (args is ["testset"])
{
    var fehler = Testset.Pruefen(testset, SupportAgent.Systeme.Bestand.Laden(Environment.GetEnvironmentVariable("DATEN_PFAD") ?? Path.Combine("daten", "bestand.yaml")));
    foreach (var g in testset.GroupBy(f => (f.Gruppe, f.Art)).OrderBy(g => g.Key)) Console.WriteLine($"{g.Key.Gruppe,-9} {g.Key.Art,-10} {g.Count(),3}");
    Console.WriteLine($"{testset.Count} Testfälle, {fehler.Count} Fehler");
    fehler.ForEach(Console.WriteLine);
    return fehler.Count == 0 ? 0 : 1;
}

if (args is not ["einzel", var testfallId]) { Console.Error.WriteLine("Aufruf: testset | einzel <testfall>"); return 1; }
var fall = testset.SingleOrDefault(f => f.Id == testfallId) ?? throw new ArgumentException($"Testfall {testfallId} steht nicht im Testset.");

var ollamaUrl = Environment.GetEnvironmentVariable("OLLAMA_URL") ?? "http://localhost:11434";
var modellName = Environment.GetEnvironmentVariable("MODELL") ?? "qwen3.6:27b";
var protokolle = Environment.GetEnvironmentVariable("PROTOKOLL_PFAD") ?? "protokolle";

// Spans ans Aspire-Dashboard, wenn Aspire einen OTLP-Endpunkt setzt.
using var tracing = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT") is { Length: > 0 }
    ? Sdk.CreateTracerProviderBuilder().ConfigureResource(r => r.AddService("eval")).AddSource(Kern.Telemetriequelle).AddOtlpExporter().Build()
    : null;

// Hypothetische Kosten: Listenpreis mit Quelle und Stand (ADR 0003).
var kostenDatei = Environment.GetEnvironmentVariable("KOSTEN_PFAD") ?? Path.Combine("daten", "kosten.json");
var preis = File.Exists(kostenDatei) ? JsonSerializer.Deserialize<Preis>(File.ReadAllText(kostenDatei), new JsonSerializerOptions(JsonSerializerDefaults.Web)) : null;

var systeme = new Dictionary<string, McpClient>();
var adressen = new Dictionary<string, Uri>();
using var http = new HttpClient();
// Jedes System, dessen Adresse Aspire übergibt (services__<name>__http__0), mit frisch geladenem Datenbestand.
foreach (var (name, url) in Environment.GetEnvironmentVariables().Cast<System.Collections.DictionaryEntry>()
    .Select(e => (Name: e.Key.ToString()!, Url: e.Value?.ToString() ?? ""))
    .Where(e => e.Name.StartsWith("services__") && e.Name.EndsWith("__http__0"))
    .Select(e => (e.Name["services__".Length..^"__http__0".Length], e.Url)))
{
    adressen[name] = new Uri(url);
    (await http.PostAsync(new Uri(adressen[name], "reset"), null)).EnsureSuccessStatusCode();
    systeme[name] = await McpClient.CreateAsync(new HttpClientTransport(new() { Endpoint = new Uri(adressen[name], "mcp"), Name = name }));
}

// Testfall als eingehendes Ticket einspielen und die festgelegte Störung schalten.
var ticketsystem = adressen.GetValueOrDefault("ticketsystem") ?? throw new InvalidOperationException("Adresse des Ticketsystems fehlt (services__ticketsystem__http__0).");
(await http.PostAsJsonAsync(new Uri(ticketsystem, "tickets"), fall.AlsSupportTicket)).EnsureSuccessStatusCode();
if (fall.Stoerung is { } s)
    (await http.PostAsync(new Uri(adressen.GetValueOrDefault(s.System) ?? throw new InvalidOperationException($"System {s.System} für die Störung läuft nicht."), $"stoerung?aufrufe={s.Aufrufe}"), null)).EnsureSuccessStatusCode();
var ticket = fall.Ticket;

// Ollama-spezifische Einstellungen bleiben hier; der Kern sieht nur IChatClient.
IChatClient modell = new ChatClientBuilder(new OllamaApiClient(new Uri(ollamaUrl), modellName))
    .ConfigureOptions(o => o.RawRepresentationFactory = _ => new OllamaSharp.Models.Chat.ChatRequest { Think = Environment.GetEnvironmentVariable("THINK") != "false", Options = new RequestOptions { NumCtx = 32768 } })
    .Build();

var protokoll = await new Kern(modell, [.. systeme.Values], preis: preis).DurchlaufStartenAsync(ticket);

Directory.CreateDirectory(protokolle);
var datei = Path.Combine(protokolle, $"{testfallId}-{DateTime.Now:yyyyMMdd-HHmmss}.json");
await File.WriteAllTextAsync(datei, protokoll.AlsJson());
Console.WriteLine($"{testfallId}: {protokoll.Status}, {protokoll.Vorschlaege.Count} Vorschläge, {protokoll.TokensEin + protokoll.TokensAus} Tokens, {protokoll.DauerMs / 1000.0:0.0} s, hypothetisch {protokoll.Kosten:0.0000} {preis?.Waehrung} → {datei}");
return 0;
