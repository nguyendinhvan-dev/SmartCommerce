using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;

namespace SmartCommerce.Application.Interfaces;

public interface IReviewService
{
    Task<ApiResponse<ReviewDto>> GetByIdAsync(int id);
    Task<ApiResponse<IEnumerable<ReviewDto>>> GetByProductIdAsync(int productId);
    Task<ApiResponse<IEnumerable<ReviewDto>>> GetByUserIdAsync(int userId);
    Task<ApiResponse<ReviewDto>> CreateReviewAsync(int userId, CreateReviewDto createReviewDto);
    Task<ApiResponse<ReviewDto>> UpdateReviewAsync(int id, int userId, UpdateReviewDto updateReviewDto);
    Task<ApiResponse> DeleteAsync(int id, int userId);
}
