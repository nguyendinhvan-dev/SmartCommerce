using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;

namespace SmartCommerce.Application.Interfaces;

public interface ICartService
{
    Task<ApiResponse<CartDto>> GetCartAsync(int userId);
    Task<ApiResponse<CartDto>> AddToCartAsync(int userId, AddToCartDto addToCartDto);
    Task<ApiResponse<CartDto>> UpdateCartItemAsync(int userId, UpdateCartItemDto updateCartItemDto);
    Task<ApiResponse<CartDto>> RemoveFromCartAsync(int userId, int cartItemId);
    Task<ApiResponse> ClearCartAsync(int userId);
}
