using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;
using SmartCommerce.Application.Interfaces;
using SmartCommerce.Domain.Interfaces;

namespace SmartCommerce.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        IJwtService jwtService,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto registerDto)
    {
        try
        {
            var validator = new RegisterDtoValidator();
            var validationResult = await validator.ValidateAsync(registerDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<AuthResponseDto>.ErrorResponse("Validation failed", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            if (await _userRepository.EmailExistsAsync(registerDto.Email))
            {
                return ApiResponse<AuthResponseDto>.ErrorResponse("Email already exists");
            }

            var user = new Domain.Entities.User
            {
                Email = registerDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                PhoneNumber = registerDto.PhoneNumber,
                Address = registerDto.Address,
                Role = "Customer",
                IsActive = true
            };

            await _userRepository.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            var token = _jwtService.GenerateToken(user.Id, user.Email, user.Role);
            var refreshToken = _jwtService.GenerateRefreshToken();

            var userDto = _mapper.Map<UserDto>(user);
            var authResponse = new AuthResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                User = userDto,
                Expiration = DateTime.UtcNow.AddHours(24)
            };

            _logger.LogInformation("User registered successfully: {Email}", user.Email);
            return ApiResponse<AuthResponseDto>.SuccessResponse(authResponse, "Registration successful");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration");
            return ApiResponse<AuthResponseDto>.ErrorResponse("An error occurred during registration");
        }
    }

    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto loginDto)
    {
        try
        {
            var validator = new LoginDtoValidator();
            var validationResult = await validator.ValidateAsync(loginDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<AuthResponseDto>.ErrorResponse("Validation failed", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            var user = await _userRepository.GetByEmailWithPasswordAsync(loginDto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                return ApiResponse<AuthResponseDto>.ErrorResponse("Invalid email or password");
            }

            if (!user.IsActive)
            {
                return ApiResponse<AuthResponseDto>.ErrorResponse("Account is inactive");
            }

            var token = _jwtService.GenerateToken(user.Id, user.Email, user.Role);
            var refreshToken = _jwtService.GenerateRefreshToken();

            var userDto = _mapper.Map<UserDto>(user);
            var authResponse = new AuthResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                User = userDto,
                Expiration = DateTime.UtcNow.AddHours(24)
            };

            _logger.LogInformation("User logged in successfully: {Email}", user.Email);
            return ApiResponse<AuthResponseDto>.SuccessResponse(authResponse, "Login successful");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login: {Message}", ex.Message);
            return ApiResponse<AuthResponseDto>.ErrorResponse($"An error occurred during login: {ex.Message}");
        }
    }

    public async Task<ApiResponse<UserDto>> GetCurrentUserAsync(int userId)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return ApiResponse<UserDto>.ErrorResponse("User not found");
            }

            var userDto = _mapper.Map<UserDto>(user);
            return ApiResponse<UserDto>.SuccessResponse(userDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current user");
            return ApiResponse<UserDto>.ErrorResponse("An error occurred");
        }
    }
}
