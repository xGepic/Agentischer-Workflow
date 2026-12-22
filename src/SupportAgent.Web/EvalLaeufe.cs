namespace SupportAgent.Web;

/// Die im Repo gespeicherten Eval-Läufe (eval/<gruppe>-<zeit>/). Bevorzugt der neueste Prüflauf.
public static class EvalLaeufe
{
    static string Pfad => Environment.GetEnvironmentVariable("EVAL_PFAD") ?? "eval";

    public static DirectoryInfo? Neuester()
    {
        // Die Demo zeigt genau den Lauf, aus dem sie erzeugt wird.
        if (Environment.GetEnvironmentVariable("EVAL_LAUF") is { Length: > 0 } fest) return new DirectoryInfo(fest);
        if (!Directory.Exists(Pfad)) return null;
        var laeufe = new DirectoryInfo(Pfad).GetDirectories().Where(d => d.GetFiles("*.json").Length > 0).ToList();
        return laeufe.Where(d => d.Name.StartsWith("pruefung")).MaxBy(d => d.LastWriteTimeUtc)
            ?? laeufe.MaxBy(d => d.LastWriteTimeUtc);
    }
}
