// Eval-Konsole. Bisher nur: dotnet run -- einzel <ticketId>  (ein Durchlauf gegen das echte Modell, Protokoll als JSON)
// Erwartet die Systeme unter services__<name>__http__0 (setzt Aspire) und Ollama unter OLLAMA_URL.
using System.Text.Json;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using OllamaSharp;
using OllamaSharp.Models;
using SupportAgent;

Console.OutputEncoding = System.Text.Encoding.UTF8;
if (args is not ["einzel", var ticketId]) { Console.Error.WriteLine("Aufruf: einzel <ticketId>"); return 1; }

var ollamaUrl = Environment.GetEnvironmentVariable("OLLAMA_URL") ?? "http://localhost:11434";
var modellName = Environment.GetEnvironmentVariable("MODELL") ?? "qwen3.6:27b";
var protokolle = Environment.GetEnvironmentVariable("PROTOKOLL_PFAD") ?? "protokolle";

var systeme = new Dictionary<string, McpClient>();
foreach (var name in new[] { "crm", "ticketsystem", "abrechnung", "email" })
{
    var url = Environment.GetEnvironmentVariable($"services__{name}__http__0") ?? throw new InvalidOperationException($"Adresse von {name} fehlt (services__{name}__http__0).");
    systeme[name] = await McpClient.CreateAsync(new HttpClientTransport(new() { Endpoint = new Uri(new Uri(url), "mcp"), Name = name }));
}

// Ticket aus dem Ticketsystem holen.
var roh = await systeme["ticketsystem"].CallToolAsync("ticket_lesen", new Dictionary<string, object?> { ["ticketId"] = ticketId });
var t = JsonDocument.Parse(roh.Content.OfType<TextContentBlock>().Single().Text).RootElement;
var ticket = new Ticket(ticketId, t.GetProperty("absender").GetString()!, t.GetProperty("betreff").GetString()!, t.GetProperty("text").GetString()!);

// Ollama-spezifische Einstellungen bleiben hier; der Kern sieht nur IChatClient.
IChatClient modell = new ChatClientBuilder(new OllamaApiClient(new Uri(ollamaUrl), modellName))
    .ConfigureOptions(o => o.RawRepresentationFactory = _ => new OllamaSharp.Models.Chat.ChatRequest { Think = Environment.GetEnvironmentVariable("THINK") != "false", Options = new RequestOptions { NumCtx = 32768 } })
    .Build();

var protokoll = await new Kern(modell, [.. systeme.Values]).DurchlaufStartenAsync(ticket);

Directory.CreateDirectory(protokolle);
var datei = Path.Combine(protokolle, $"{ticketId}-{DateTime.Now:yyyyMMdd-HHmmss}.json");
await File.WriteAllTextAsync(datei, protokoll.AlsJson());
Console.WriteLine($"{ticketId}: {protokoll.Status}, {protokoll.Vorschlaege.Count} Vorschläge, {protokoll.Schritte.Sum(s => s.TokensEin + s.TokensAus)} Tokens → {datei}");
return 0;
