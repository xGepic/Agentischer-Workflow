using System.Net;
using System.Text.RegularExpressions;

namespace SupportAgent.Web;

/// Statische Demo-Seite (Ticket 19): Die Web-App rendert ihre eigenen Seiten aus den Protokollen eines gespeicherten
/// Eval-Laufs, der Generator ruft jede Seite einmal pro Sprache ab und schreibt sie mit relativen Links als HTML-Dateien.
/// Dieselben Seiten wie in der App, nur ohne Knopf und ohne Freigabe; Server, Modell und Grafikkarte braucht die Ausgabe nicht.
public static partial class Demo
{
    /// Die App läuft als Aufzeichnung: kein Einspielen, keine Freigabe.
    public static bool Aktiv => Environment.GetEnvironmentVariable("DEMO") == "1";

    static readonly string[] Sprachen = ["de", "en"];

    public static async Task ErzeugenAsync(WebApplication app, string ziel)
    {
        await app.StartAsync();
        try
        {
            var basis = new Uri(app.Urls.First());
            foreach (var sprache in Sprachen)
            {
                var cookies = new CookieContainer();
                cookies.Add(basis, new Cookie(".AspNetCore.Culture", Uri.EscapeDataString($"c={(sprache == "en" ? "en" : "de-AT")}|uic={(sprache == "en" ? "en" : "de-AT")}")));
                using var http = new HttpClient(new HttpClientHandler { CookieContainer = cookies, AllowAutoRedirect = false }) { BaseAddress = basis };
                var ordner = Path.Combine(ziel, sprache);
                Directory.CreateDirectory(ordner);

                // Jede erreichbare Seite der App, ausgehend von der Startseite.
                var offen = new Queue<string>(["/"]);
                var gesehen = new HashSet<string>(["/"]);
                while (offen.TryDequeue(out var pfad))
                {
                    var antwort = await http.GetAsync(pfad);
                    if (!antwort.IsSuccessStatusCode) throw new InvalidOperationException($"{pfad}: HTTP {(int)antwort.StatusCode}");
                    var html = await antwort.Content.ReadAsStringAsync();
                    foreach (Match m in Link().Matches(html))
                    {
                        var ziel2 = WebUtility.HtmlDecode(m.Groups[2].Value);
                        if (IstSeite(ziel2) && gesehen.Add(ziel2)) offen.Enqueue(ziel2);
                    }
                    await File.WriteAllTextAsync(Path.Combine(ordner, Datei(pfad)), Umschreiben(html));
                }

                // Stylesheet und Skript mit ihrem Namen samt Fingerabdruck daneben legen.
                foreach (Match datei in Asset().Matches(await http.GetStringAsync("/")))
                    await File.WriteAllBytesAsync(Path.Combine(ordner, datei.Groups[1].Value), await http.GetByteArrayAsync("/" + datei.Groups[1].Value));
                Console.WriteLine($"{sprache}: {gesehen.Count} Seiten → {ordner}");
            }
            await File.WriteAllTextAsync(Path.Combine(ziel, "index.html"),
                "<!DOCTYPE html><html lang=\"de\"><meta charset=\"utf-8\"><meta http-equiv=\"refresh\" content=\"0; url=de/index.html\"><title>Support-Agent</title><a href=\"de/index.html\">Support-Agent</a></html>");
        }
        finally { await app.StopAsync(); }
    }

    /// Seiten der App; Sprachwechsel, Formularziele und fremde Adressen sind keine.
    static bool IstSeite(string href) => href.StartsWith('/') && !href.StartsWith("//") && !href.StartsWith("/sprache") && !href.StartsWith("/einspielen") && !href.Contains('#') && !Path.HasExtension(href.Split('?')[0]);

    /// "/" → index.html, "/tickets?status=Uebergeben" → tickets-status-Uebergeben.html, "/tickets/P01" → tickets-P01.html.
    public static string Datei(string pfad) =>
        pfad == "/" ? "index.html" : Regex.Replace(pfad.TrimStart('/'), "[/?&=]+", "-") + ".html";

    static string Umschreiben(string html)
    {
        html = html.Replace("<base href=\"/\" />", "");
        // Sprachwahl: dieselbe Seite im Nachbarordner der anderen Sprache.
        html = Sprachlink().Replace(html, m => $"href=\"../{m.Groups[1].Value}/{Datei(Uri.UnescapeDataString(WebUtility.HtmlDecode(m.Groups[2].Value)))}\"");
        return Link().Replace(html, m =>
        {
            var href = WebUtility.HtmlDecode(m.Groups[2].Value);
            return IstSeite(href) ? $"{m.Groups[1].Value}=\"{Datei(href)}\"" : m.Value;
        });
    }

    [GeneratedRegex("(href|action)=\"([^\"]*)\"")]
    private static partial Regex Link();

    [GeneratedRegex("href=\"/sprache/(de|en)\\?zurueck=([^\"]*)\"")]
    private static partial Regex Sprachlink();

    [GeneratedRegex("(?:href|src)=\"((?:app|thema)\\.[^\"/]*\\.(?:css|js))\"")]
    private static partial Regex Asset();
}
