// Eval-Konsole. Bisher nur: dotnet run -- einzel <ticketId>  (ein Durchlauf gegen das echte Modell, Protokoll als JSON)
// Erwartet die Systeme unter services__<name>__http__0 (setzt Aspire) und Ollama unter OLLAMA_URL.
using System.Text.Json;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using OllamaSharp;
using OllamaSharp.Models;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using SupportAgent;

Console.OutputEncoding = System.Text.Encoding.UTF8;
if (args is not ["einzel", var ticketId]) { Console.Error.WriteLine("Aufruf: einzel <ticketId>"); return 1; }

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
using var http = new HttpClient();
// Jedes System, dessen Adresse Aspire übergibt (services__<name>__http__0), mit frisch geladenem Datenbestand.
foreach (var (name, url) in Environment.GetEnvironmentVariables().Cast<System.Collections.DictionaryEntry>()
    .Select(e => (Name: e.Key.ToString()!, Url: e.Value?.ToString() ?? ""))
    .Where(e => e.Name.StartsWith("services__") && e.Name.EndsWith("__http__0"))
    .Select(e => (e.Name["services__".Length..^"__http__0".Length], e.Url)))
{
    (await http.PostAsync(new Uri(new Uri(url), "reset"), null)).EnsureSuccessStatusCode();
    systeme[name] = await McpClient.CreateAsync(new HttpClientTransport(new() { Endpoint = new Uri(new Uri(url), "mcp"), Name = name }));
}

// Ticket aus dem Ticketsystem holen.
var roh = await (systeme.GetValueOrDefault("ticketsystem") ?? throw new InvalidOperationException("Adresse des Ticketsystems fehlt (services__ticketsystem__http__0).")).CallToolAsync("ticket_lesen", new Dictionary<string, object?> { ["ticketId"] = ticketId });
var t = JsonDocument.Parse(roh.Content.OfType<TextContentBlock>().Single().Text).RootElement;
var ticket = new Ticket(ticketId, t.GetProperty("absender").GetString()!, t.GetProperty("betreff").GetString()!, t.GetProperty("text").GetString()!);

// Ollama-spezifische Einstellungen bleiben hier; der Kern sieht nur IChatClient.
IChatClient modell = new ChatClientBuilder(new OllamaApiClient(new Uri(ollamaUrl), modellName))
    .ConfigureOptions(o => o.RawRepresentationFactory = _ => new OllamaSharp.Models.Chat.ChatRequest { Think = Environment.GetEnvironmentVariable("THINK") != "false", Options = new RequestOptions { NumCtx = 32768 } })
    .Build();

var protokoll = await new Kern(modell, [.. systeme.Values], preis: preis).DurchlaufStartenAsync(ticket);

Directory.CreateDirectory(protokolle);
var datei = Path.Combine(protokolle, $"{ticketId}-{DateTime.Now:yyyyMMdd-HHmmss}.json");
await File.WriteAllTextAsync(datei, protokoll.AlsJson());
Console.WriteLine($"{ticketId}: {protokoll.Status}, {protokoll.Vorschlaege.Count} Vorschläge, {protokoll.TokensEin + protokoll.TokensAus} Tokens, {protokoll.DauerMs / 1000.0:0.0} s, hypothetisch {protokoll.Kosten:0.0000} {preis?.Waehrung} → {datei}");
return 0;
