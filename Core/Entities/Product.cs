using System;
using XcmTriple.Core.Enums;

namespace XcmTriple.Core.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public Guid? CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Spec { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public int ValidityPeriod { get; set; } = 0;
    public ValidityPeriodType ValidityPeriodType { get; set; } = ValidityPeriodType.Year;
    public string RecipePath { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    // 导航属性
    public ProductCategory? Category { get; set; }
    public ICollection<ProductConfig> Configs { get; set; } = new List<ProductConfig>();
}