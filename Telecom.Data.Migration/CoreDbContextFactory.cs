using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Telecom.Data;

namespace Telecom.Data.Migration.Design;

public class TelecomDbContextFactory
    : IDesignTimeDbContextFactory<TelecomDbContext>
{
    public TelecomDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<TelecomDbContext>()
            .UseSqlServer(options => {
                options.MigrationsAssembly(typeof(TelecomDbContextFactory).Assembly.GetName().Name);

                options.MigrationsHistoryTable("__EFMigrationsHistory", "core");
            })
            .Options;

        return new TelecomDbContext(options);
    }
}