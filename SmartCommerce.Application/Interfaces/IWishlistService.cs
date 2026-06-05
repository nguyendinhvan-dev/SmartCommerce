using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;

namespace SmartCommerce.Application.Interfaces;

public interface IWishlistService
{
    Task<ApiResponse<IEnumerable<WishlistDto>>> GetWishlistAsync(int userId);
    Task<ApiResponse<WishlistDto>> AddToWishlistAsync(int userId, AddToWishlistDto addToWishlistDto);
    Task<ApiResponse> RemoveFromWishlistAsync(int userId, int productId);
    Task<ApiResponse<bool>> IsInWishlistAsync(int userId, int productId);
}
