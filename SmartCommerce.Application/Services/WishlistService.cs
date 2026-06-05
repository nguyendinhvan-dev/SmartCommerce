using AutoMapper;
using Microsoft.Extensions.Logging;
using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;
using SmartCommerce.Application.Interfaces;
using SmartCommerce.Domain.Interfaces;

namespace SmartCommerce.Application.Services;

public class WishlistService : IWishlistService
{
    private readonly IWishlistRepository _wishlistRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<WishlistService> _logger;

    public WishlistService(
        IWishlistRepository wishlistRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<WishlistService> logger)
    {
        _wishlistRepository = wishlistRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponse<IEnumerable<WishlistDto>>> GetWishlistAsync(int userId)
    {
        try
        {
            var wishlist = await _wishlistRepository.GetByUserIdAsync(userId);
            var wishlistDtos = _mapper.Map<IEnumerable<WishlistDto>>(wishlist);
            return ApiResponse<IEnumerable<WishlistDto>>.SuccessResponse(wishlistDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting wishlist for user: {UserId}", userId);
            return ApiResponse<IEnumerable<WishlistDto>>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<WishlistDto>> AddToWishlistAsync(int userId, AddToWishlistDto addToWishlistDto)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(addToWishlistDto.ProductId);
            if (product == null || !product.IsActive)
            {
                return ApiResponse<WishlistDto>.ErrorResponse("Product not found or inactive");
            }

            var existingItem = await _wishlistRepository.GetByUserAndProductAsync(userId, addToWishlistDto.ProductId);
            if (existingItem != null)
            {
                return ApiResponse<WishlistDto>.ErrorResponse("Product already in wishlist");
            }

            var wishlist = new Domain.Entities.Wishlist
            {
                UserId = userId,
                ProductId = addToWishlistDto.ProductId,
                AddedAt = DateTime.UtcNow
            };

            await _wishlistRepository.AddAsync(wishlist);
            await _unitOfWork.SaveChangesAsync();

            var wishlistDto = _mapper.Map<WishlistDto>(wishlist);
            _logger.LogInformation("Product added to wishlist for user: {UserId}, Product: {ProductId}", userId, addToWishlistDto.ProductId);
            return ApiResponse<WishlistDto>.SuccessResponse(wishlistDto, "Product added to wishlist");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding product to wishlist for user: {UserId}", userId);
            return ApiResponse<WishlistDto>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse> RemoveFromWishlistAsync(int userId, int productId)
    {
        try
        {
            var wishlistItem = await _wishlistRepository.GetByUserAndProductAsync(userId, productId);
            if (wishlistItem == null)
            {
                return ApiResponse.ErrorResponse("Product not found in wishlist");
            }

            await _wishlistRepository.DeleteAsync(wishlistItem);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Product removed from wishlist for user: {UserId}, Product: {ProductId}", userId, productId);
            return ApiResponse.SuccessResponse("Product removed from wishlist");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing product from wishlist for user: {UserId}", userId);
            return ApiResponse.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<bool>> IsInWishlistAsync(int userId, int productId)
    {
        try
        {
            var wishlistItem = await _wishlistRepository.GetByUserAndProductAsync(userId, productId);
            var isInWishlist = wishlistItem != null;
            return ApiResponse<bool>.SuccessResponse(isInWishlist);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking wishlist for user: {UserId}", userId);
            return ApiResponse<bool>.ErrorResponse("An error occurred");
        }
    }
}
