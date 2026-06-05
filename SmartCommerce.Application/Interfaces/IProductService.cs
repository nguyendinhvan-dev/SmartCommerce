using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;

namespace SmartCommerce.Application.Interfaces;

public interface IProductService
{
    Task<ApiResponse<ProductDto>> GetByIdAsync(int id);
    Task<ApiResponse<IEnumerable<ProductDto>>> GetAllAsync();
    Task<ApiResponse<IEnumerable<ProductDto>>> GetByCategoryAsync(int categoryId);
    Task<ApiResponse<IEnumerable<ProductDto>>> GetFeaturedProductsAsync();
    Task<ApiResponse<IEnumerable<ProductDto>>> SearchProductsAsync(string searchTerm);
    Task<ApiResponse<ProductDto>> CreateAsync(CreateProductDto productDto);
    Task<ApiResponse<ProductDto>> UpdateAsync(int id, UpdateProductDto productDto);
    Task<ApiResponse> DeleteAsync(int id);
}
