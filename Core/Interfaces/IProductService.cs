using System.Threading.Tasks;
using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.DTOs.Product;

namespace XcmTriple.Core.Interfaces;

public interface IProductService
{
    Task<PagedResponse<ProductDto>> GetAllAsync(ProductQueryRequest request);
    Task<ProductDto?> GetByIdAsync(Guid id);
    Task<ProductDto?> GetByCodeAsync(string code);
    Task<ProductDto> CreateAsync(CreateProductRequest request);
    Task<ProductDto> UpdateAsync(Guid id, UpdateProductRequest request);
    Task<bool> DeleteAsync(Guid id);
    Task<byte[]> ExportAsync(ProductQueryRequest request);
    Task<int> ImportAsync(byte[] fileBytes);
}