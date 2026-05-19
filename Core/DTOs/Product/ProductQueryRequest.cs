using XcmTriple.Core.DTOs.Common;

namespace XcmTriple.Core.DTOs.Product;

public class ProductQueryRequest : PagedRequest
{
    public string? Name { get; set; }
    public string? Code { get; set; }
    public Guid? CategoryId { get; set; }
    public bool? IsActive { get; set; }
}