using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using XcmTriple.Core.Entities;

namespace XcmTriple.Infrastructure.Data.Configurations;

public class ConfigurationEntityConfig : IEntityTypeConfiguration<XcmTriple.Core.Entities.Configuration>
{
    public void Configure(EntityTypeBuilder<XcmTriple.Core.Entities.Configuration> builder)
    {
        builder.ToTable("Configurations");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Key).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Value).IsRequired();
        builder.Property(c => c.ConfigType).HasConversion<string>();
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.HasIndex(c => c.Key).IsUnique();
    }
}