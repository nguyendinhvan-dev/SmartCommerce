using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;

namespace SmartCommerce.Application.Interfaces;

public interface IOrderService
{
    Task<ApiResponse<OrderDto>> GetByIdAsync(int id);
    Task<ApiResponse<IEnumerable<OrderDto>>> GetByUserIdAsync(int userId);
    Task<ApiResponse<IEnumerable<OrderDto>>> GetAllAsync();
    Task<ApiResponse<OrderDto>> CreateOrderAsync(int userId, CreateOrderDto createOrderDto);
    Task<ApiResponse<OrderDto>> UpdateOrderStatusAsync(int id, UpdateOrderStatusDto updateOrderStatusDto);
    Task<ApiResponse> DeleteAsync(int id);
}
