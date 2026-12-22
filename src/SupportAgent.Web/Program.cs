using System.Net.Http.Json;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using SupportAgent;
using SupportAgent.Web;
using SupportAgent.Web.Components;

// dotnet run -- demo <lauf-ordner> <ziel>: statische Demo aus einem gespeicherten Eval-Lauf (Ticket 19).
if (args is ["demo", var demoLauf, _])
{
    Environment.SetEnvironmentVariable("DEMO", "1");
    Environment.SetEnvironmentVariable("PROTOKOLL_PFAD", demoLauf);
    Environment.SetEnvironmentVariable("EVAL_LAUF", demoLauf);
    Environment.SetEnvironmentVariable("ASPNETCORE_URLS", "http://127.0.0.1:0");
}

var builder = WebApplication.CreateBuilder(args);
// Der Demo-Befehl läuft auch außerhalb der Entwicklungsumgebung und braucht trotzdem app.css aus wwwroot.
if (args is ["demo", ..]) builder.WebHost.UseStaticWebAssets();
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
// Sprache der Oberfläche aus dem Cookie (Ticket 18); Deutsch, solange nichts gewählt ist.
string[] sprachen = ["de-AT", "en"];
app.UseRequestLocalization(o =>
{
    o.SetDefaultCulture(sprachen[0]).AddSupportedCultures(sprachen).AddSupportedUICultures(sprachen);
    o.RequestCultureProviders = [new CookieRequestCultureProvider()];
});
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>();

app.MapGet("/sprache/{sprache}", (string sprache, string? zurueck, HttpContext http) =>
{
    var kultur = sprache == "en" ? "en" : "de-AT";
    http.Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName,
        CookieRequestCultureProvider.MakeCookieValue(new(kultur)), new() { MaxAge = TimeSpan.FromDays(365), IsEssential = true, SameSite = SameSiteMode.Lax });
    // Nur auf eigene Seiten zurück, nie auf eine fremde Adresse.
    return Results.LocalRedirect(zurueck is { Length: > 0 } z && z.StartsWith('/') && !z.StartsWith("//") && !z.StartsWith("/\\") ? z : "/");
});

// Ein Übungsticket als eingehendes Ticket einspielen: ins Ticketsystem und in die Warteschlange.
app.MapPost("/einspielen", async ([FromForm] string testfall, Agent agent, Durchlaeufe durchlaeufe, IHttpClientFactory http) =>
{
    if (Demo.Aktiv) return Results.BadRequest("In der Demo läuft kein Modell.");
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

if (args is ["demo", _, var demoZiel])
{
    await Demo.ErzeugenAsync(app, demoZiel);
    return;
}

app.Run();
