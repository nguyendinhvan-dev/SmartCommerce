using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;

namespace SmartCommerce.Application.Interfaces;

public interface ICategoryService
{
    Task<ApiResponse<CategoryDto>> GetByIdAsync(int id);
    Task<ApiResponse<IEnumerable<CategoryDto>>> GetAllAsync();
    Task<ApiResponse<IEnumerable<CategoryDto>>> GetActiveCategoriesAsync();
    Task<ApiResponse<CategoryDto>> CreateAsync(CreateCategoryDto categoryDto);
    Task<ApiResponse<CategoryDto>> UpdateAsync(int id, UpdateCategoryDto categoryDto);
    Task<ApiResponse> DeleteAsync(int id);
}
