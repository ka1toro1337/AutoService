using AutoService.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoService.Data.Configurations;

public class OrderServiceConfiguration
    : IEntityTypeConfiguration<OrderService>
{
    public void Configure(EntityTypeBuilder<OrderService> builder)
    {
        builder.ToTable("OrderServices", table =>
        {
            table.HasCheckConstraint(
                "CK_OrderServices_Quantity",
                "\"Quantity\" > 0"
            );

            table.HasCheckConstraint(
                "CK_OrderServices_PriceAtCreation",
                "\"PriceAtCreation\" > 0"
            );
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Quantity)
            .IsRequired();

        builder.Property(x => x.PriceAtCreation)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(x => x.RepairOrder)
            .WithMany(x => x.OrderServices)
            .HasForeignKey(x => x.RepairOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Service)
            .WithMany(x => x.OrderServices)
            .HasForeignKey(x => x.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(x => x.LineTotal);
    }
}