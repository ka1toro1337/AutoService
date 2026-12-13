
using AutoService.Core.Repositories.Interfaces;
using AutoService.Data.Context;
using AutoService.Data.Repositories.Implementations;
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

        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<ICarRepository, CarRepository>();
        services.AddScoped<IMasterRepository, MasterRepository>();
        services.AddScoped<IServiceRepository, ServiceRepository>();
        services.AddScoped<IRepairOrderRepository, RepairOrderRepository>();

        return services;
    }
}
