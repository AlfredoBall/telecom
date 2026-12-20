using Microsoft.EntityFrameworkCore;
using Wolverine;
using Telecom.Hub;
using Telecom.Message.Processing;
using Telecom.Data;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddMessagingWorker(builder.Configuration);
builder.UseWolverine(opts => opts.Include<TelecomProcessingExtension>());

builder.Services.AddDbContext<TelecomDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("telecomdb")));
builder.Build().Run();
