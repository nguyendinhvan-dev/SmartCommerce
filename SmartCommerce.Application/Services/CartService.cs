using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;
using SmartCommerce.Application.Interfaces;
using SmartCommerce.Domain.Interfaces;

namespace SmartCommerce.Application.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<CartService> _logger;

    public CartService(
        ICartRepository cartRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<CartService> logger)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponse<CartDto>> GetCartAsync(int userId)
    {
        try
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);
            if (cart == null)
            {
                cart = new Domain.Entities.Cart { UserId = userId };
                await _cartRepository.AddAsync(cart);
                await _unitOfWork.SaveChangesAsync();
            }

            var cartDto = _mapper.Map<CartDto>(cart);
            cartDto.TotalAmount = cart.CartItems.Sum(ci => ci.Quantity * ci.UnitPrice);
            cartDto.TotalItems = cart.CartItems.Sum(ci => ci.Quantity);

            return ApiResponse<CartDto>.SuccessResponse(cartDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cart for user: {UserId}", userId);
            return ApiResponse<CartDto>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<CartDto>> AddToCartAsync(int userId, AddToCartDto addToCartDto)
    {
        try
        {
            var validator = new AddToCartDtoValidator();
            var validationResult = await validator.ValidateAsync(addToCartDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<CartDto>.ErrorResponse("Validation failed", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            var product = await _productRepository.GetByIdAsync(addToCartDto.ProductId);
            if (product == null || !product.IsActive)
            {
                return ApiResponse<CartDto>.ErrorResponse("Product not found or inactive");
            }

            if (product.Stock < addToCartDto.Quantity)
            {
                return ApiResponse<CartDto>.ErrorResponse("Insufficient stock");
            }

            var cart = await _cartRepository.GetByUserIdAsync(userId);
            if (cart == null)
            {
                cart = new Domain.Entities.Cart { UserId = userId };
                await _cartRepository.AddAsync(cart);
            }

            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == addToCartDto.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += addToCartDto.Quantity;
                existingItem.UnitPrice = product.Price;
            }
            else
            {
                var cartItem = new Domain.Entities.CartItem
                {
                    CartId = cart.Id,
                    ProductId = addToCartDto.ProductId,
                    Quantity = addToCartDto.Quantity,
                    UnitPrice = product.Price
                };
                cart.CartItems.Add(cartItem);
            }

            cart.LastUpdated = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync();

            var updatedCart = await _cartRepository.GetByUserIdAsync(userId);
            var cartDto = _mapper.Map<CartDto>(updatedCart);
            cartDto.TotalAmount = updatedCart.CartItems.Sum(ci => ci.Quantity * ci.UnitPrice);
            cartDto.TotalItems = updatedCart.CartItems.Sum(ci => ci.Quantity);

            _logger.LogInformation("Item added to cart for user: {UserId}, Product: {ProductId}", userId, addToCartDto.ProductId);
            return ApiResponse<CartDto>.SuccessResponse(cartDto, "Item added to cart");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding item to cart for user: {UserId}", userId);
            return ApiResponse<CartDto>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<CartDto>> UpdateCartItemAsync(int userId, UpdateCartItemDto updateCartItemDto)
    {
        try
        {
            var validator = new UpdateCartItemDtoValidator();
            var validationResult = await validator.ValidateAsync(updateCartItemDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<CartDto>.ErrorResponse("Validation failed", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            var cart = await _cartRepository.GetByUserIdAsync(userId);
            if (cart == null)
            {
                return ApiResponse<CartDto>.ErrorResponse("Cart not found");
            }

            var cartItem = cart.CartItems.FirstOrDefault(ci => ci.Id == updateCartItemDto.CartItemId);
            if (cartItem == null)
            {
                return ApiResponse<CartDto>.ErrorResponse("Cart item not found");
            }

            var product = await _productRepository.GetByIdAsync(cartItem.ProductId);
            if (product == null || product.Stock < updateCartItemDto.Quantity)
            {
                return ApiResponse<CartDto>.ErrorResponse("Insufficient stock");
            }

            cartItem.Quantity = updateCartItemDto.Quantity;
            cart.LastUpdated = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            var updatedCart = await _cartRepository.GetByUserIdAsync(userId);
            var cartDto = _mapper.Map<CartDto>(updatedCart);
            cartDto.TotalAmount = updatedCart.CartItems.Sum(ci => ci.Quantity * ci.UnitPrice);
            cartDto.TotalItems = updatedCart.CartItems.Sum(ci => ci.Quantity);

            _logger.LogInformation("Cart item updated for user: {UserId}, Item: {CartItemId}", userId, updateCartItemDto.CartItemId);
            return ApiResponse<CartDto>.SuccessResponse(cartDto, "Cart item updated");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating cart item for user: {UserId}", userId);
            return ApiResponse<CartDto>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<CartDto>> RemoveFromCartAsync(int userId, int cartItemId)
    {
        try
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);
            if (cart == null)
            {
                return ApiResponse<CartDto>.ErrorResponse("Cart not found");
            }

            var cartItem = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (cartItem == null)
            {
                return ApiResponse<CartDto>.ErrorResponse("Cart item not found");
            }

            cart.CartItems.Remove(cartItem);
            cart.LastUpdated = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            var updatedCart = await _cartRepository.GetByUserIdAsync(userId);
            var cartDto = _mapper.Map<CartDto>(updatedCart);
            cartDto.TotalAmount = updatedCart.CartItems.Sum(ci => ci.Quantity * ci.UnitPrice);
            cartDto.TotalItems = updatedCart.CartItems.Sum(ci => ci.Quantity);

            _logger.LogInformation("Item removed from cart for user: {UserId}, Item: {CartItemId}", userId, cartItemId);
            return ApiResponse<CartDto>.SuccessResponse(cartDto, "Item removed from cart");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing item from cart for user: {UserId}", userId);
            return ApiResponse<CartDto>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse> ClearCartAsync(int userId)
    {
        try
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);
            if (cart == null)
            {
                return ApiResponse.ErrorResponse("Cart not found");
            }

            cart.CartItems.Clear();
            cart.LastUpdated = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Cart cleared for user: {UserId}", userId);
            return ApiResponse.SuccessResponse("Cart cleared");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing cart for user: {UserId}", userId);
            return ApiResponse.ErrorResponse("An error occurred");
        }
    }
}
