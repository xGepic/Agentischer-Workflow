var builder = DistributedApplication.CreateBuilder(args);

// Ollama läuft nativ unter Windows (einfachster GPU-Weg) und wird nur per Adresse eingebunden (ADR 0003).
var ollamaUrl = builder.Configuration["OllamaUrl"] ?? "http://localhost:11434";
var daten = Path.GetFullPath(Path.Combine(builder.AppHostDirectory, "..", "..", "daten", "bestand.yaml"));
var protokolle = Path.GetFullPath(Path.Combine(builder.AppHostDirectory, "..", "..", "protokolle"));
var kosten = Path.GetFullPath(Path.Combine(builder.AppHostDirectory, "..", "..", "daten", "kosten.json"));
var testset = Path.GetFullPath(Path.Combine(builder.AppHostDirectory, "..", "..", "daten", "testset.yaml"));
var evalLaeufe = Path.GetFullPath(Path.Combine(builder.AppHostDirectory, "..", "..", "eval"));

// Jedes System ist ein eigener Prozess desselben Projekts.
var systeme = SupportAgent.Systeme.SystemServer.Systeme.Keys
    .Select(name => builder.AddDotnetProject(name, "../SupportAgent.Systeme")
        .WithArgs(name)
        .WithEnvironment("DATEN_PFAD", daten)
        .WithHttpEndpoint())
    .ToList();

// Ein Durchlauf gegen das echte Modell, nur auf Knopfdruck im Dashboard (braucht die Grafikkarte).
var eval = builder.AddDotnetProject("eval", "../SupportAgent.Eval")
    .WithArgs("einzel", "U01")
    .WithEnvironment("OLLAMA_URL", ollamaUrl)
    .WithEnvironment("PROTOKOLL_PFAD", protokolle)
    .WithEnvironment("KOSTEN_PFAD", kosten)
    .WithEnvironment("TESTSET_PFAD", testset)
    .WithExplicitStart();
foreach (var s in systeme) eval.WithReference(s.GetEndpoint("http")).WaitFor(s);

// Die Web-App: Ticketliste und Freigabe-Seite; Durchläufe laufen in ihrem Hintergrunddienst.
var web = builder.AddDotnetProject("web", "../SupportAgent.Web")
    .WithEnvironment("OLLAMA_URL", ollamaUrl)
    .WithEnvironment("PROTOKOLL_PFAD", Path.Combine(protokolle, "web"))
    .WithEnvironment("KOSTEN_PFAD", kosten)
    .WithEnvironment("TESTSET_PFAD", testset)
    .WithEnvironment("EVAL_PFAD", evalLaeufe)
    .WithEnvironment("DASHBOARD_URL", builder.Configuration["ASPNETCORE_URLS"]?.Split(';')[0] ?? "")
    .WithHttpEndpoint();
foreach (var s in systeme) web.WithReference(s.GetEndpoint("http")).WaitFor(s);

builder.Build().Run();
