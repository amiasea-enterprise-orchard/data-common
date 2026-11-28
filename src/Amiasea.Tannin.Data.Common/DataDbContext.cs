using Microsoft.EntityFrameworkCore;
using Amiasea.Tannin.Data.Common;

namespace Amiasea.Tannin.Data.Common;

public abstract class DataDbContext(DbContextOptions options)
    : DbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        if (Environment.GetEnvironmentVariable("DATACORE_READ_UNCOMMITTED") == "true")
        {
            optionsBuilder.AddInterceptors(
                new ReadUncommittedConnectionInterceptor());
        }
    }
}