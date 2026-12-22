using System.Text.Json;
using System.Text.RegularExpressions;

namespace SupportAgent.Web.Components;

/// Darstellung von Protokollwerten. Feste Texte und ihre Übersetzung stehen in Texte.
public static partial class Anzeige
{
    public static string Wert(JsonElement e) => e.ValueKind == JsonValueKind.String ? e.GetString()! : e.GetRawText();

    /// Ein Feld aus der JSON-Eingabe eines Werkzeugaufrufs; null, wenn es fehlt oder die Eingabe kein JSON-Objekt ist.
    public static string? Feld(string? json, string name)
    {
        try
        {
            using var doc = JsonDocument.Parse(json ?? "");
            return doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty(name, out var wert) ? Wert(wert) : null;
        }
        catch (JsonException) { return null; }
    }

    /// Zerlegt den Entwurf in Sätze und kennzeichnet die, die eine der Marken enthalten.
    public static IEnumerable<(string Satz, bool Markiert)> Saetze(string entwurf, IReadOnlyCollection<string> marken) =>
        SatzEnde().Split(entwurf).Select(s => (s, marken.Any(m => s.Contains($"[{m}]"))));

    [GeneratedRegex(@"(?<=[.!?\n])")]
    private static partial Regex SatzEnde();
}
