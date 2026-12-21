using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using SupportAgent;
using SupportAgent.Web;
using SupportAgent.Web.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents();
builder.Services.AddSingleton(new Ablage(Environment.GetEnvironmentVariable("PROTOKOLL_PFAD") ?? Path.Combine("protokolle", "web")));
builder.Services.AddSingleton<Agent>();
builder.Services.AddSingleton<Durchlaeufe>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<Durchlaeufe>());
builder.Services.AddHttpClient();
// Spans ans Aspire-Dashboard, wenn Aspire einen OTLP-Endpunkt setzt.
if (Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT") is { Length: > 0 })
    builder.Services.AddOpenTelemetry()
        .ConfigureResource(r => r.AddService("web"))
        .WithTracing(t => t.AddAspNetCoreInstrumentation().AddSource(Kern.Telemetriequelle))
        .UseOtlpExporter();

var app = builder.Build();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>();

// Ein Übungsticket als eingehendes Ticket einspielen: ins Ticketsystem und in die Warteschlange.
app.MapPost("/einspielen", async ([FromForm] string testfall, Agent agent, Durchlaeufe durchlaeufe, IHttpClientFactory http) =>
{
    var fall = Anbindung.Testset().SingleOrDefault(f => f.Id == testfall && f.Gruppe == "uebung");
    if (fall is null) return Results.BadRequest($"Kein Übungsticket {testfall}.");
    var id = $"{fall.Id}-{DateTime.Now:MMddHHmmss}";
    var supportTicket = fall.AlsSupportTicket;
    supportTicket.Id = id;
    var ticketsystem = agent.Adressen.GetValueOrDefault("ticketsystem") ?? throw new InvalidOperationException("Adresse des Ticketsystems fehlt.");
    (await http.CreateClient().PostAsJsonAsync(new Uri(ticketsystem, "tickets"), supportTicket)).EnsureSuccessStatusCode();
    durchlaeufe.Einreihen(fall.Ticket with { Id = id });
    return Results.Redirect($"/tickets/{id}");
});

app.Run();
