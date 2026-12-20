using Telecom.Aspire;

var builder = DistributedApplication.CreateBuilder(args);

var messaging = builder.AddAppMessaging();

builder.AddDotnetProject("hub", "../Telecom.Hub/Telecom.Hub.csproj")
    .WithReference(messaging)
    .WaitFor(messaging);

builder.Build().Run();
