using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BookHub.Persistence;

public sealed class BookHubDbContextFactory : IDesignTimeDbContextFactory<BookHubDbContext>
{
    public BookHubDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<BookHubDbContext>();
        builder.UseSqlite($"Data Source={BookHubPaths.DatabasePath}");
        return new BookHubDbContext(builder.Options);
    }
}
