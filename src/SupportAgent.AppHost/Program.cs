var builder = DistributedApplication.CreateBuilder(args);

// Ollama läuft nativ unter Windows (einfachster GPU-Weg) und wird nur per Adresse eingebunden (ADR 0003).
var ollamaUrl = builder.Configuration["OllamaUrl"] ?? "http://localhost:11434";
var daten = Path.GetFullPath(Path.Combine(builder.AppHostDirectory, "..", "..", "daten", "bestand.yaml"));
var protokolle = Path.GetFullPath(Path.Combine(builder.AppHostDirectory, "..", "..", "protokolle"));

// Jedes System ist ein eigener Prozess desselben Projekts.
var systeme = new[] { "crm", "ticketsystem", "abrechnung", "email" }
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
    .WithExplicitStart();
foreach (var s in systeme) eval.WithReference(s.GetEndpoint("http")).WaitFor(s);

builder.Build().Run();
