using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;

namespace SmartCommerce.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto registerDto);
    Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto loginDto);
    Task<ApiResponse<UserDto>> GetCurrentUserAsync(int userId);
}
