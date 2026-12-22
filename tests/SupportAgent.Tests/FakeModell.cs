using Microsoft.Extensions.AI;

namespace SupportAgent.Tests;

/// Spielt ein festes Skript aus Modellantworten ab und merkt sich, welche Tools angeboten wurden.
sealed class FakeModell(params ChatResponse[] skript) : IChatClient
{
    readonly Queue<ChatResponse> antworten = new(skript);
    public List<IReadOnlyList<string>> AngeboteneTools { get; } = [];
    public List<IReadOnlyList<ChatMessage>> Anfragen { get; } = [];
    /// So lange braucht jede Antwort; bricht beim Abbruch des Aufrufs ab.
    public TimeSpan Verzoegerung { get; init; }

    public async Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (Verzoegerung > TimeSpan.Zero) await Task.Delay(Verzoegerung, cancellationToken);
        Anfragen.Add(messages.ToList());
        AngeboteneTools.Add(options?.Tools?.Select(t => t.Name).ToList() ?? []);
        if (antworten.Count == 0) throw new InvalidOperationException("Skript des Fake-Modells ist zu Ende.");
        return antworten.Dequeue();
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    public object? GetService(Type serviceType, object? serviceKey = null) => null;
    public void Dispose() { }

    // Bausteine für Skripte
    static int nr;
    public static ChatResponse Text(string text) => Mit(new ChatMessage(ChatRole.Assistant, text));
    public static ChatResponse Einordnung(string kategorie, string dringlichkeit = "normal") =>
        Text($$"""{"kategorie":"{{kategorie}}","dringlichkeit":"{{dringlichkeit}}"}""");
    public static ChatResponse Tool(string name, object? args = null) => Tools((name, args));
    public static ChatResponse Tools(params (string Name, object? Args)[] aufrufe) =>
        Mit(new ChatMessage(ChatRole.Assistant, aufrufe.Select(a => (AIContent)new FunctionCallContent($"c{++nr}", a.Name, Argumente(a.Args))).ToList()));
    /// Schlägt eine Aktion vor und liest in derselben Antwort vorher ihre Pflichtquellen (Kern.Pflichtquellen), wie es der Agent muss.
    public static ChatResponse Vorschlag(string typ, object parameter, string begruendung = "weil")
    {
        var kundeId = Argumente(parameter)?.GetValueOrDefault("kundeId")?.ToString();
        var lesen = Kern.Pflichtquellen.GetValueOrDefault(typ, []).Select(q => q.Split(':', 2) is [var tool, var wert]
            ? (tool, (object?)new { dokumentId = wert }) : (q, new { kundeId }));
        return Tools([.. lesen, ("aktion_vorschlagen", new { typ, parameter, begruendung })]);
    }
    /// Schlägt eine Aktion vor, ohne vorher etwas gelesen zu haben.
    public static ChatResponse VorschlagOhneRecherche(string typ, object parameter, string begruendung = "weil") =>
        Tool("aktion_vorschlagen", new { typ, parameter, begruendung });
    public static ChatResponse Uebergeben(string grund) => Tool("uebergeben", new { grund });

    static Dictionary<string, object?>? Argumente(object? args) => args is null ? null :
        System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object?>>(System.Text.Json.JsonSerializer.Serialize(args));
    static ChatResponse Mit(ChatMessage m) => new(m) { Usage = new() { InputTokenCount = 100, OutputTokenCount = 10 } };
}
