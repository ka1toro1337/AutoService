using AutoService.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoService.Data.Configurations;

public class RepairOrderConfiguration
    : IEntityTypeConfiguration<RepairOrder>
{
    public void Configure(EntityTypeBuilder<RepairOrder> builder)
    {
        builder.ToTable("RepairOrders");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DateReceived)
            .IsRequired();

        builder.Property(x => x.FaultDescription)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Ignore(x => x.TotalAmount);

        builder.HasOne(x => x.Client)
            .WithMany(x => x.RepairOrders)
            .HasForeignKey(x => x.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Car)
            .WithMany(x => x.RepairOrders)
            .HasForeignKey(x => x.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Master)
            .WithMany(x => x.RepairOrders)
            .HasForeignKey(x => x.MasterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.OrderServices)
            .WithOne(x => x.RepairOrder)
            .HasForeignKey(x => x.RepairOrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}