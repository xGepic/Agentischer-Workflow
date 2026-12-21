using System.Text.Json;

namespace SupportAgent.Systeme;

/// Hält den veränderbaren Bestand eines Systems; Zuruecksetzen lädt die YAML-Datei neu.
public sealed class Zustand(string datenPfad)
{
    public Bestand Bestand { get; private set; } = Bestand.Laden(datenPfad);
    public void Zuruecksetzen() => Bestand = Bestand.Laden(datenPfad);
}

public static class SystemServer
{
    public static readonly IReadOnlyDictionary<string, Type> Systeme = new Dictionary<string, Type>
    {
        ["crm"] = typeof(Crm),
        ["ticketsystem"] = typeof(Ticketsystem),
        ["abrechnung"] = typeof(Abrechnung),
        ["email"] = typeof(EmailAusgang),
    };

    /// Baut den MCP-Server eines Systems: MCP unter /mcp, dazu /reset und /zustand für Tests und Eval (nicht für den Agenten).
    public static WebApplication Bauen(string system, string datenPfad, string[]? args = null)
    {
        if (!Systeme.TryGetValue(system, out var tools)) throw new ArgumentException($"Unbekanntes System '{system}'. Bekannt: {string.Join(", ", Systeme.Keys)}");
        var builder = WebApplication.CreateBuilder(args ?? []);
        builder.Logging.SetMinimumLevel(LogLevel.Warning);
        builder.Services.AddSingleton(new Zustand(datenPfad));
        builder.Services.AddMcpServer(o => o.ServerInfo = new() { Name = system, Version = "1.0" })
            .WithHttpTransport(o => o.Stateless = true).WithTools([tools]);
        var app = builder.Build();
        app.MapMcp("/mcp");
        app.MapPost("/reset", (Zustand z) => { z.Zuruecksetzen(); return Results.NoContent(); });
        app.MapGet("/zustand", (Zustand z) => Results.Json(z.Bestand, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
        return app;
    }

    /// Startet ein System im laufenden Prozess auf einem freien Port (für Tests) und liefert die Basisadresse.
    public static async Task<(WebApplication App, Uri Adresse)> StartenAsync(string system, string datenPfad)
    {
        var app = Bauen(system, datenPfad, ["--urls", "http://127.0.0.1:0"]);
        await app.StartAsync();
        var adresse = app.Urls.First();
        return (app, new Uri(adresse));
    }
}
