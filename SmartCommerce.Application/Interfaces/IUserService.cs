using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;

namespace SmartCommerce.Application.Interfaces;

public interface IUserService
{
    Task<ApiResponse<UserDto>> GetByIdAsync(int id);
    Task<ApiResponse<IEnumerable<UserDto>>> GetAllAsync();
    Task<ApiResponse<UserDto>> UpdateAsync(int id, UpdateUserDto updateUserDto);
    Task<ApiResponse> DeleteAsync(int id);
    Task<ApiResponse> ChangeStatusAsync(int id, bool isActive);
}
