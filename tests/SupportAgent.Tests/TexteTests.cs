using System.Globalization;
using System.Text.RegularExpressions;
using SupportAgent.Web.Components;

namespace SupportAgent.Tests;

/// Ticket 18: Jeder feste Text der Oberfläche hat eine englische Fassung.
public sealed class TexteTests
{
    static string Quellordner([System.Runtime.CompilerServices.CallerFilePath] string hier = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(hier)!, "..", "..", "src", "SupportAgent.Web", "Components"));

    [Fact]
    public void Jeder_feste_Text_in_den_Komponenten_hat_eine_englische_Fassung()
    {
        // L("…") und F("…", …), auch in Bedingungen wie L(x ? "a" : "b").
        var texte = Directory.EnumerateFiles(Quellordner(), "*.*", SearchOption.AllDirectories)
            .Where(f => f.EndsWith(".razor") || f.EndsWith(".cs"))
            .SelectMany(f => Regex.Matches(File.ReadAllText(f), @"\b[LF]\(([^;\n]*?)\)(?=[\s<""@;,)}])").SelectMany(m => Regex.Matches(m.Groups[1].Value, "\"((?:[^\"\\\\]|\\\\.)*)\"").Select(t => t.Groups[1].Value)))
            .Where(t => Regex.IsMatch(t, "[a-zäöüß]{2,}") && t is not ("ja" or "nein" or "gestoppt" or "mensch"))
            .Distinct().ToList();

        Assert.NotEmpty(texte);
        var fehlend = texte.Where(t => !Texte.En.ContainsKey(t)).ToList();
        Assert.True(fehlend.Count == 0, "Ohne Übersetzung: " + string.Join(" | ", fehlend));
    }

    [Fact]
    public void Status_Regeln_und_feste_Werte_erscheinen_auf_Englisch()
    {
        var vorher = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
        try
        {
            Assert.All(Enum.GetValues<Status>(), s => Assert.True(Texte.En.Values.Contains(Texte.Text(s)), $"{s}"));
            Assert.All(Enum.GetValues<Regel>(), r => Assert.True(Texte.En.Values.Contains(Texte.Text(r)), $"{r}"));
            Assert.All(Kern.Kategorien, k => Assert.NotEqual(k, Texte.Wert(k)));
            Assert.Equal("high", Texte.Wert("hoch"));
            Assert.Equal("Book credit", Texte.Aktion("gutschrift_buchen"));
            Assert.Equal("Amount", Texte.Parametername("betrag"));
        }
        finally { CultureInfo.CurrentUICulture = vorher; }
    }
}
