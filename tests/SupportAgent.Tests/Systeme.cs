using Microsoft.AspNetCore.Builder;
using System.Net.Http.Json;
using System.Text.Json;
using ModelContextProtocol.Client;
using SupportAgent.Systeme;

namespace SupportAgent.Tests;

/// Startet die echten Mock-MCP-Server im Testprozess, einmal für alle Tests.
public sealed class SystemeFixture : IAsyncLifetime
{
    readonly List<WebApplication> apps = [];
    readonly Dictionary<string, Uri> adressen = [];
    public List<McpClient> Clients { get; } = [];
    readonly HttpClient http = new();

    public async Task InitializeAsync()
    {
        var daten = Path.Combine(AppContext.BaseDirectory, "testdaten.yaml");
        foreach (var system in SystemServer.Systeme.Keys)
        {
            var (app, adresse) = await SystemServer.StartenAsync(system, daten);
            apps.Add(app); adressen[system] = adresse;
            Clients.Add(await McpClient.CreateAsync(new HttpClientTransport(new() { Endpoint = new Uri(adresse, "mcp") })));
        }
    }

    public async Task ZuruecksetzenAsync()
    {
        foreach (var a in adressen.Values) (await http.PostAsync(new Uri(a, "reset"), null)).EnsureSuccessStatusCode();
    }

    /// Schaltet eine Störung ein: die nächsten n Tool-Aufrufe schlagen fehl, ohne n dauerhaft.
    public async Task StoerungAsync(string system, int? aufrufe = null) =>
        (await http.PostAsync(new Uri(adressen[system], aufrufe is null ? "stoerung" : $"stoerung?aufrufe={aufrufe}"), null)).EnsureSuccessStatusCode();

    /// Zustand eines Systems nach dem Durchlauf, so wie ihn das System selbst meldet.
    public async Task<JsonElement> ZustandAsync(string system) =>
        await http.GetFromJsonAsync<JsonElement>(new Uri(adressen[system], "zustand"));

    public async Task DisposeAsync()
    {
        foreach (var c in Clients) await c.DisposeAsync();
        foreach (var a in apps) await a.DisposeAsync();
    }
}

[CollectionDefinition("Systeme")]
public sealed class SystemeCollection : ICollectionFixture<SystemeFixture>;
