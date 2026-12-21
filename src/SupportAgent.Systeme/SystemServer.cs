using System.Text.Json;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace SupportAgent.Systeme;

/// Hält den veränderbaren Bestand eines Systems; Zuruecksetzen lädt die YAML-Datei neu.
public sealed class Zustand(string datenPfad)
{
    public Bestand Bestand { get; private set; } = Bestand.Laden(datenPfad);
    /// Störungsschalter: so viele Tool-Aufrufe schlagen noch mit 503 fehl; -1 heißt dauerhaft.
    int stoerung;
    public int Stoerung { get { lock (this) return stoerung; } set { lock (this) stoerung = value; } }
    public void Zuruecksetzen() { Bestand = Bestand.Laden(datenPfad); Stoerung = 0; }

    public bool StoerungGreift()
    {
        lock (this)
        {
            if (stoerung == 0) return false;
            if (stoerung > 0) stoerung--;
            return true;
        }
    }
}

public static class SystemServer
{
    public static readonly IReadOnlyDictionary<string, Type> Systeme = new Dictionary<string, Type>
    {
        ["crm"] = typeof(Crm),
        ["ticketsystem"] = typeof(Ticketsystem),
        ["abrechnung"] = typeof(Abrechnung),
        ["email"] = typeof(EmailAusgang),
        ["produktadmin"] = typeof(ProduktAdmin),
        ["wissensquelle"] = typeof(Wissensquelle),
    };

    /// Baut den MCP-Server eines Systems: MCP unter /mcp, dazu /reset, /stoerung und /zustand für Tests und Eval (nicht für den Agenten).
    public static WebApplication Bauen(string system, string datenPfad, string[]? args = null)
    {
        if (!Systeme.TryGetValue(system, out var tools)) throw new ArgumentException($"Unbekanntes System '{system}'. Bekannt: {string.Join(", ", Systeme.Keys)}");
        var builder = WebApplication.CreateBuilder(args ?? []);
        builder.Logging.SetMinimumLevel(LogLevel.Warning);
        builder.Services.AddSingleton(new Zustand(datenPfad));
        // Spans gehen nur raus, wenn Aspire einen OTLP-Endpunkt setzt; in Tests bleibt es still.
        if (builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] is { Length: > 0 })
            builder.Services.AddOpenTelemetry()
                .ConfigureResource(r => r.AddService(system))
                .WithTracing(t => t.AddAspNetCoreInstrumentation().AddSource("Experimental.ModelContextProtocol", "ModelContextProtocol"))
                .UseOtlpExporter();
        builder.Services.AddMcpServer(o => o.ServerInfo = new() { Name = system, Version = "1.0" })
            .WithHttpTransport(o => o.Stateless = true).WithTools([tools]);
        var app = builder.Build();
        // Eine Störung trifft nur Tool-Aufrufe, nicht das Auflisten der Tools.
        app.Use(async (ctx, next) =>
        {
            if (ctx.Request.Path.StartsWithSegments("/mcp") && HttpMethods.IsPost(ctx.Request.Method))
            {
                ctx.Request.EnableBuffering();
                string? methode = null;
                try
                {
                    using var doc = await JsonDocument.ParseAsync(ctx.Request.Body);
                    if (doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty("method", out var m) && m.ValueKind == JsonValueKind.String)
                        methode = m.GetString();
                }
                catch (JsonException) { } // ungültiges JSON beantwortet der MCP-Endpunkt selbst
                ctx.Request.Body.Position = 0;
                if (methode == "tools/call"
                    && ctx.RequestServices.GetRequiredService<Zustand>().StoerungGreift())
                {
                    ctx.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                    return;
                }
            }
            await next();
        });
        app.MapMcp("/mcp");
        app.MapPost("/reset", (Zustand z) => { z.Zuruecksetzen(); return Results.NoContent(); });
        app.MapPost("/stoerung", (Zustand z, int? aufrufe) => { z.Stoerung = aufrufe ?? -1; return Results.NoContent(); });
        // Eingehendes Ticket (Testfall oder Web-App) ins Ticketsystem einspielen; /reset entfernt es wieder.
        app.MapPost("/tickets", (Zustand z, SupportTicket t) => { z.Bestand.Tickets.RemoveAll(x => x.Id == t.Id); z.Bestand.Tickets.Add(t); return Results.NoContent(); });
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
