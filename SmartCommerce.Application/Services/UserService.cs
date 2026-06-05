using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;
using SmartCommerce.Application.Interfaces;
using SmartCommerce.Domain.Interfaces;

namespace SmartCommerce.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponse<UserDto>> GetByIdAsync(int id)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return ApiResponse<UserDto>.ErrorResponse("User not found");
            }

            var userDto = _mapper.Map<UserDto>(user);
            return ApiResponse<UserDto>.SuccessResponse(userDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by id: {UserId}", id);
            return ApiResponse<UserDto>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<IEnumerable<UserDto>>> GetAllAsync()
    {
        try
        {
            var users = await _userRepository.GetAllAsync();
            var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);
            return ApiResponse<IEnumerable<UserDto>>.SuccessResponse(userDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all users");
            return ApiResponse<IEnumerable<UserDto>>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<UserDto>> UpdateAsync(int id, UpdateUserDto updateUserDto)
    {
        try
        {
            var validator = new UpdateUserDtoValidator();
            var validationResult = await validator.ValidateAsync(updateUserDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<UserDto>.ErrorResponse("Validation failed", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return ApiResponse<UserDto>.ErrorResponse("User not found");
            }

            _mapper.Map(updateUserDto, user);
            user.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            var userDto = _mapper.Map<UserDto>(user);
            _logger.LogInformation("User updated successfully: {UserId}", id);
            return ApiResponse<UserDto>.SuccessResponse(userDto, "User updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user: {UserId}", id);
            return ApiResponse<UserDto>.ErrorResponse("An error occurred during user update");
        }
    }

    public async Task<ApiResponse> DeleteAsync(int id)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return ApiResponse.ErrorResponse("User not found");
            }

            user.IsDeleted = true;
            user.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("User deleted successfully: {UserId}", id);
            return ApiResponse.SuccessResponse("User deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user: {UserId}", id);
            return ApiResponse.ErrorResponse("An error occurred during user deletion");
        }
    }

    public async Task<ApiResponse> ChangeStatusAsync(int id, bool isActive)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return ApiResponse.ErrorResponse("User not found");
            }

            user.IsActive = isActive;
            user.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("User status changed: {UserId}, IsActive: {IsActive}", id, isActive);
            return ApiResponse.SuccessResponse("User status changed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error changing user status: {UserId}", id);
            return ApiResponse.ErrorResponse("An error occurred");
        }
    }
}
