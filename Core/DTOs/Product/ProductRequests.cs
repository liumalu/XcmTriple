using XcmTriple.Core.Enums;

namespace XcmTriple.Core.DTOs.Product;

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public Guid? CategoryId { get; set; }
    public string Spec { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public int ValidityPeriod { get; set; }
    public ValidityPeriodType ValidityPeriodType { get; set; }
    public string RecipePath { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateProductRequest
{
    public string? Name { get; set; }
    public Guid? CategoryId { get; set; }
    public string? Spec { get; set; }
    public string? Model { get; set; }
    public string? Unit { get; set; }
    public int? ValidityPeriod { get; set; }
    public ValidityPeriodType? ValidityPeriodType { get; set; }
    public string? RecipePath { get; set; }
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
}