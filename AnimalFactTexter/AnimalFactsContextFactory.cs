using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AnimalFactTexter;

// Lets the EF command-line tool create the context without running your app.
public class AnimalFactsContextFactory : IDesignTimeDbContextFactory<AnimalFactsContext>
{
    public AnimalFactsContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("SQL_CONNECTION_STRING")
            ?? throw new InvalidOperationException("Set SQL_CONNECTION_STRING first.");

        var options = new DbContextOptionsBuilder<AnimalFactsContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new AnimalFactsContext(options);
    }
}