using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using XcmTriple.Core.Entities;

namespace XcmTriple.Infrastructure.Data.Configurations;

public class DetectionTaskEntityConfig : IEntityTypeConfiguration<DetectionTask>
{
    public void Configure(EntityTypeBuilder<DetectionTask> builder)
    {
        builder.ToTable("DetectionTasks");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Name).IsRequired().HasMaxLength(200);
        builder.Property(t => t.Status).HasConversion<string>();
        builder.Property(t => t.TotalCount).HasDefaultValue(0);
        builder.Property(t => t.OkCount).HasDefaultValue(0);
        builder.Property(t => t.NgCount).HasDefaultValue(0);
        builder.HasOne(t => t.Product)
            .WithMany()
            .HasForeignKey(t => t.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}