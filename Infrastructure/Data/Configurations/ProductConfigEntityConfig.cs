using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using XcmTriple.Core.Entities;
using XcmTriple.Core.Enums;

namespace XcmTriple.Infrastructure.Data.Configurations;

public class ProductConfigEntityConfig : IEntityTypeConfiguration<ProductConfig>
{
    public void Configure(EntityTypeBuilder<ProductConfig> builder)
    {
        builder.ToTable("ProductConfigs");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.ConfigJson).IsRequired();
        builder.Property(p => p.IsActive).HasDefaultValue(true);
        builder.Property(p => p.AlgorithmPath).HasMaxLength(500);
        builder.Property(p => p.AlgorithmName).HasMaxLength(100);
        builder.Property(p => p.OcrParserType).HasDefaultValue(OcrParserType.SemicolonDelimited);
        builder.HasOne(p => p.Product)
            .WithMany(p => p.Configs)
            .HasForeignKey(p => p.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}