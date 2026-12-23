using System.Collections;
using System.Text.Json;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using OllamaSharp;
using OllamaSharp.Models;
using SupportAgent;

/// Wie Eval-Konsole und Web-App an Modell, Systeme und Listenpreis kommen. Alles kommt aus Umgebungsvariablen, die Aspire setzt.
public static class Anbindung
{
    /// Jedes System, dessen Adresse Aspire übergibt (services__<name>__http__0).
    public static Dictionary<string, Uri> Systemadressen() =>
        Environment.GetEnvironmentVariables().Cast<DictionaryEntry>()
            .Select(e => (Name: e.Key.ToString()!, Url: e.Value?.ToString() ?? ""))
            .Where(e => e.Name.StartsWith("services__") && e.Name.EndsWith("__http__0"))
            .ToDictionary(e => e.Name["services__".Length..^"__http__0".Length], e => new Uri(e.Url));

    public static Task<McpClient> VerbindenAsync(string name, Uri adresse) =>
        McpClient.CreateAsync(new HttpClientTransport(new() { Endpoint = new Uri(adresse, "mcp"), Name = name }));

    /// Ollama-spezifische Einstellungen bleiben hier; der Kern sieht nur IChatClient.
    public static IChatClient Modell() =>
        // Länger als das Zeitlimit des Kerns (4 Minuten): Bricht der HttpClient zuerst ab, stürzt der Durchlauf ab, statt das Ticket zu übergeben.
        new ChatClientBuilder(new OllamaApiClient(
                new HttpClient { BaseAddress = new Uri(Environment.GetEnvironmentVariable("OLLAMA_URL") ?? "http://localhost:11434"), Timeout = TimeSpan.FromMinutes(5) },
                Environment.GetEnvironmentVariable("MODELL") ?? "qwen3.6:27b"))
            .ConfigureOptions(o => o.RawRepresentationFactory = _ => new OllamaSharp.Models.Chat.ChatRequest { Think = Environment.GetEnvironmentVariable("THINK") != "false", Options = new RequestOptions { NumCtx = 32768 } })
            .Build();

    /// Hypothetische Kosten: Listenpreis mit Quelle und Stand (ADR 0003); null ohne Preisdatei.
    public static Preis? Preis()
    {
        var datei = Environment.GetEnvironmentVariable("KOSTEN_PFAD") ?? Path.Combine("daten", "kosten.json");
        return File.Exists(datei) ? JsonSerializer.Deserialize<Preis>(File.ReadAllText(datei), new JsonSerializerOptions(JsonSerializerDefaults.Web)) : null;
    }

    public static List<Testfall> Testset() =>
        global::Testset.Laden(Environment.GetEnvironmentVariable("TESTSET_PFAD") ?? Path.Combine("daten", "testset.yaml"));
}
