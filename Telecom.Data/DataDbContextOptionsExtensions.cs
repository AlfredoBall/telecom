using Microsoft.EntityFrameworkCore;

namespace Telecom.Data;

public static class DataDbContextOptionsExtensions
{
    public static DbContextOptionsBuilder UseReadUncommitted(
        this DbContextOptionsBuilder optionsBuilder,
        bool enabled = false)
    {
        if (enabled)
        {
            
        }

        return optionsBuilder;
    }
}