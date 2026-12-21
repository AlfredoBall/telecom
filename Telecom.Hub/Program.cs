using Microsoft.EntityFrameworkCore;
using JasperFx.CodeGeneration;
using Wolverine;
using Telecom.Hub;
using Telecom.Message.Processing;
using Telecom.Data;
using Telecom.Message.Contract;
using Telecom.Message.Processing.MessageHandlers;
using Wolverine.AzureServiceBus;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddMessagingWorker(builder.Configuration);
var messagingConnectionString = builder.Configuration.GetConnectionString("messaging")
    ?? throw new InvalidOperationException("ConnectionStrings:messaging is missing.");

builder.UseWolverine(opts =>
{
    opts.Discovery.IncludeAssembly(typeof(TelecomProcessingExtension).Assembly);
    opts.Discovery.IncludeType<CandidateListingHandler>();
    opts.Discovery.IncludeType<QualifyListingHandler>();
    opts.Discovery.IncludeType<ItemizeListingHandler>();
    opts.Discovery.IncludeType<ValuateListingHandler>();
    opts.CodeGeneration.AlwaysUseServiceLocationFor<TelecomDbContext>();
    opts.UseAzureServiceBus(messagingConnectionString);
    opts.PublishMessage<QualifyListingMessage>()
        .ToAzureServiceBusTopic("listing-processing");
});

builder.Services.AddDbContext<TelecomDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("telecomdb")));
builder.Build().Run();
