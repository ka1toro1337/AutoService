using AutoService.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoService.Data.Configurations;

public class MasterConfiguration : IEntityTypeConfiguration<Master>
{
    public void Configure(EntityTypeBuilder<Master> builder)
    {
        builder.ToTable("Masters");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Specialization)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasMany(x => x.RepairOrders)
            .WithOne(x => x.Master)
            .HasForeignKey(x => x.MasterId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}