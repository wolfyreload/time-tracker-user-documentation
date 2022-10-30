using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TaskTracker.Database;

/*
 * We need this code to use the "dotnet ef migrations" command line tools
 * if this isn't here then entity framework tries to run the Program.cs file to instantiate
 * the DB context which fails
 */
public class TrackerDBContextFactory : IDesignTimeDbContextFactory<TrackerDBContext>
{
    public TrackerDBContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TrackerDBContext>();
        optionsBuilder.UseSqlite("Data Source=:memory:");

        return new TrackerDBContext(optionsBuilder.Options);
    }
}
