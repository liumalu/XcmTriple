using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using XcmTriple.Core.Entities;

namespace XcmTriple.Infrastructure.Data.Configurations;

public class DetectionLogEntityConfig : IEntityTypeConfiguration<DetectionLog>
{
    public void Configure(EntityTypeBuilder<DetectionLog> builder)
    {
        builder.ToTable("DetectionLogs");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Barcode).IsRequired().HasMaxLength(100);
        builder.Property(d => d.Result).HasConversion<string>();
        builder.Property(d => d.ImagePath).HasMaxLength(500);
        builder.Property(d => d.RejectReason).HasMaxLength(500);
        builder.HasIndex(d => d.DetectionTime);
        builder.HasIndex(d => d.TaskId);
        builder.HasOne(d => d.Task)
            .WithMany(t => t.DetectionLogs)
            .HasForeignKey(d => d.TaskId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}