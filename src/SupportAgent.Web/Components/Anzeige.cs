using System.Text.Json;
using System.Text.RegularExpressions;

namespace SupportAgent.Web.Components;

/// Texte für die Oberfläche. Die Übersetzung ins Englische folgt in Ticket 18.
public static partial class Anzeige
{
    public static string Text(Status s) => s switch
    {
        Status.Laeuft => "läuft",
        Status.WartetAufFreigabe => "wartet auf Freigabe",
        Status.Ausgefuehrt => "ausgeführt",
        Status.Uebergeben => "übergeben",
        _ => s.ToString(),
    };

    public static string Wert(JsonElement e) => e.ValueKind == JsonValueKind.String ? e.GetString()! : e.GetRawText();

    /// Zerlegt den Entwurf in Sätze und kennzeichnet die, die eine der Marken enthalten.
    public static IEnumerable<(string Satz, bool Markiert)> Saetze(string entwurf, IReadOnlyCollection<string> marken) =>
        SatzEnde().Split(entwurf).Select(s => (s, marken.Any(m => s.Contains($"[{m}]"))));

    [GeneratedRegex(@"(?<=[.!?\n])")]
    private static partial Regex SatzEnde();
}
