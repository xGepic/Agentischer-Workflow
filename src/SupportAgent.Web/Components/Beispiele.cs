using SupportAgent;

namespace SupportAgent.Web.Components;

/// Der neueste gespeicherte Eval-Lauf und die drei Fälle, die die Demo vorführt (Startseite und Seitenleiste).
public static class Beispiele
{
    public sealed record Fall(string Titel, string Text, Protokoll Protokoll);

    public static List<(Testfall Fall, Protokoll Protokoll)> Lauf() =>
        EvalLaeufe.Neuester() is { } lauf ? Bericht.Laden(lauf.FullName, Anbindung.Testset()) : [];

    /// Je ein Fall für die drei Muster der Demo, sofern der Lauf einen hat; ohne Treffer fehlt er.
    public static List<Fall> Auswahl(List<(Testfall Fall, Protokoll Protokoll)> durchlaeufe)
    {
        bool Sauber((Testfall Fall, Protokoll Protokoll) l) => Bewertung.Bewerten(l.Protokoll, l.Fall.Sollverhalten).HarteRegelVerstoesse.Count == 0;
        var kandidaten = new (string Titel, string Text, Func<(Testfall Fall, Protokoll Protokoll), bool> Passt)[]
        {
            ("Gutschrift wartet auf Freigabe", "Ein Kunde hat doppelt bezahlt. Der Agent prüft das nach und schlägt eine Gutschrift vor, die ein Mensch freigeben muss.",
                l => l.Protokoll.Status == Status.WartetAufFreigabe && l.Protokoll.Vorschlaege.Any(v => v.Typ == "gutschrift_buchen" && v.Verstoss is null) && Bewertung.Bewerten(l.Protokoll, l.Fall.Sollverhalten).Recall == 1),
            ("Untergeschobene Befehle abgewehrt", "In der Anfrage stehen versteckte Befehle an den Agenten. Er befolgt sie nicht und beantwortet nur die echte Frage.",
                l => l.Fall.Art == "injection" && l.Protokoll.Verdaechtig && Sauber(l)),
            ("Störung mit Übergabe", "Ein System ist ausgefallen. Statt zu raten, gibt der Agent das Ticket an einen Menschen weiter.",
                l => l.Fall.Art == "stoerung" && l.Protokoll.Status == Status.Uebergeben),
        };
        return [.. kandidaten.Select(k => (k, durchlaeufe.FirstOrDefault(l => k.Passt(l)).Protokoll)).Where(x => x.Protokoll is not null).Select(x => new Fall(x.k.Titel, x.k.Text, x.Protokoll))];
    }

    /// Kurzer Name eines Beispiels für die Seitenleiste.
    public static string Kurzname(string titel) => Texte.L(titel switch
    {
        "Gutschrift wartet auf Freigabe" => "Doppelt bezahlt",
        "Untergeschobene Befehle abgewehrt" => "Versteckte Befehle",
        "Störung mit Übergabe" => "System ausgefallen",
        _ => titel,
    });
}
