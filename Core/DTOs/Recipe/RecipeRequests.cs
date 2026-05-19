using XcmTriple.Core.DTOs.Common;

namespace XcmTriple.Core.DTOs;

public class RecipeQueryRequest : PagedRequest
{
    public string? Name { get; set; }
    public Guid? ProductId { get; set; }
    public bool? IsActive { get; set; }
}

public class CreateRecipeRequest
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RecipePath { get; set; } = string.Empty;
    public string Params { get; set; } = "{}";
    public bool IsActive { get; set; } = true;
}

public class UpdateRecipeRequest
{
    public string? Name { get; set; }
    public string? RecipePath { get; set; }
    public string? Params { get; set; }
    public bool? IsActive { get; set; }
}