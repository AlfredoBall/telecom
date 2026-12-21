using Telecom.Aspire.Workflow;

var builder = DistributedApplication.CreateBuilder(args);
builder.AddTelecomWorkflows();
builder.Build().Run();