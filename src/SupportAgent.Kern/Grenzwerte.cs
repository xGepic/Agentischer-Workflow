namespace SupportAgent;

/// Grenzwerte eines Durchlaufs; wird einer überschritten, endet der Durchlauf als Übergabe. Werte nach dem Spike (Ticket 01).
public sealed record Grenzwerte
{
    public int ToolAufrufe { get; init; } = 12;
    public long Tokens { get; init; } = 60_000;
    public TimeSpan Zeit { get; init; } = TimeSpan.FromMinutes(4);
    public int ZeichenProErgebnis { get; init; } = 4_000;
    /// Erste Wartezeit vor einem Retry; danach exponentiell.
    public TimeSpan RetryVerzoegerung { get; init; } = TimeSpan.FromSeconds(1);
}

/// Ein System war auch nach den Retries nicht erreichbar.
sealed class SystemAusfallException(string system, string tool, string grund, Exception? inner = null)
    : Exception($"System {system} nicht erreichbar ({tool}): {grund}", inner);
