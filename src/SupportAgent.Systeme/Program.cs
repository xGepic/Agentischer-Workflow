// Startet genau ein Mock-System als eigenen Prozess: dotnet run -- <crm|ticketsystem|abrechnung|email>
var system = args.FirstOrDefault(a => !a.StartsWith('-')) ?? throw new ArgumentException("System als erstes Argument angeben.");
var daten = Environment.GetEnvironmentVariable("DATEN_PFAD") ?? Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "daten", "bestand.yaml");
SupportAgent.Systeme.SystemServer.Bauen(system, Path.GetFullPath(daten), args.Skip(1).ToArray()).Run();
