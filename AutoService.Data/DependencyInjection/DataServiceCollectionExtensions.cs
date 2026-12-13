using AutoService.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AutoService.Data.DependencyInjection;

public static class DataServiceCollectionExtensions
{
    public static IServiceCollection AddData(
        this IServiceCollection services)
    {
        string databasePath = DatabasePath.GetDatabasePath();

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlite($"Data Source={databasePath}");
        });

        return services;
    }
}