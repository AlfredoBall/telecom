using Wolverine;
using Telecom.Hub;
using Telecom.Message.Processing;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddMessagingWorker(builder.Configuration);
builder.UseWolverine(opts => opts.Include<TelecomProcessingExtension>());
builder.Build().Run();
