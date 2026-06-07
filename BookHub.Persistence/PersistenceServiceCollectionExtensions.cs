using BookHub.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BookHub.Persistence;

public static class PersistenceServiceCollectionExtensions
{
    public static IServiceCollection AddBookHubPersistence(this IServiceCollection services)
    {
        services.AddDbContext<BookHubDbContext>(options => options.UseSqlite($"Data Source={BookHubPaths.DatabasePath}"));
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<ISettingsRepository, SettingsRepository>();
        services.AddScoped<DatabaseSeeder>();
        return services;
    }
}
