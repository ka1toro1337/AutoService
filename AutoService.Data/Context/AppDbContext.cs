using AutoService.Core.Models;
using AutoService.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();

    public DbSet<Car> Cars => Set<Car>();

    public DbSet<Master> Masters => Set<Master>();

    public DbSet<Service> Services => Set<Service>();

    public DbSet<RepairOrder> RepairOrders => Set<RepairOrder>();

    public DbSet<OrderService> OrderServices => Set<OrderService>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new ClientConfiguration());
        modelBuilder.ApplyConfiguration(new CarConfiguration());
        modelBuilder.ApplyConfiguration(new MasterConfiguration());
        modelBuilder.ApplyConfiguration(new ServiceConfiguration());
        modelBuilder.ApplyConfiguration(new RepairOrderConfiguration());
        modelBuilder.ApplyConfiguration(new OrderServiceConfiguration());
    }
}