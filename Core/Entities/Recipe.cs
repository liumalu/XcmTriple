using XcmTriple.Core.Entities;

namespace XcmTriple.Core.Entities;

public class Recipe : BaseEntity
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RecipePath { get; set; } = string.Empty;
    public string Params { get; set; } = "{}";
    public bool IsActive { get; set; } = true;

    public Product Product { get; set; } = null!;
}