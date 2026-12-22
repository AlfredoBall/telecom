using Microsoft.EntityFrameworkCore;
using JasperFx.CodeGeneration;
using Wolverine;
using Telecom.Hub;
using Telecom.Processing;
using Telecom.Data;
using Telecom.Contract.Message;
using Telecom.Processing.MessageHandlers;
using Wolverine.AzureServiceBus;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddMessagingWorker(builder.Configuration);
builder.Services.AddTelecomProcessing(builder.Configuration);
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
        .ToAzureServiceBusQueue("listing-qualification");
    opts.PublishMessage<ItemizeListingMessage>()
        .ToAzureServiceBusQueue("listing-itemization");
    opts.PublishMessage<ValuateListingMessage>()
        .ToAzureServiceBusQueue("listing-valuation");
    opts.PublishMessage<CandidateListingMessage>()
        .ToAzureServiceBusQueue("candidate-listings");
});

builder.Services.AddDbContext<TelecomDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("telecomdb")));
builder.Build().Run();
