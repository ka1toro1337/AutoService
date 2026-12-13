
using AutoService.Core.Services.Implementations;
using AutoService.Core.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace AutoService.Core.Services.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCoreServices(
        this IServiceCollection services)
    {
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<ICarService, CarService>();
        services.AddScoped<IMasterService, MasterService>();
        services.AddScoped<IServiceService, ServiceService>();
        services.AddScoped<IRepairOrderService, RepairOrderService>();

        return services;
    }
}
