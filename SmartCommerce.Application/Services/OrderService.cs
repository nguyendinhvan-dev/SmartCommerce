using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;
using SmartCommerce.Application.Interfaces;
using SmartCommerce.Domain.Interfaces;
using SmartCommerce.Domain.Entities;

namespace SmartCommerce.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<OrderService> _logger;
    private readonly IEmailService _emailService;

    public OrderService(
        IOrderRepository orderRepository,
        ICartRepository cartRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<OrderService> logger,
        IEmailService emailService)
    {
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
        _emailService = emailService;
    }

    public async Task<ApiResponse<OrderDto>> GetByIdAsync(int id)
    {
        try
        {
            var order = await _orderRepository.GetWithItemsAsync(id);
            if (order == null)
            {
                return ApiResponse<OrderDto>.ErrorResponse("Order not found");
            }

            var orderDto = _mapper.Map<OrderDto>(order);
            return ApiResponse<OrderDto>.SuccessResponse(orderDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting order by id: {OrderId}", id);
            return ApiResponse<OrderDto>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<IEnumerable<OrderDto>>> GetByUserIdAsync(int userId)
    {
        try
        {
            var orders = await _orderRepository.GetByUserIdAsync(userId);
            var orderDtos = _mapper.Map<IEnumerable<OrderDto>>(orders);
            return ApiResponse<IEnumerable<OrderDto>>.SuccessResponse(orderDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting orders for user: {UserId}", userId);
            return ApiResponse<IEnumerable<OrderDto>>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<IEnumerable<OrderDto>>> GetAllAsync()
    {
        try
        {
            var orders = await _orderRepository.GetAllAsync();
            var orderDtos = _mapper.Map<IEnumerable<OrderDto>>(orders);
            return ApiResponse<IEnumerable<OrderDto>>.SuccessResponse(orderDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all orders");
            return ApiResponse<IEnumerable<OrderDto>>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<OrderDto>> CreateOrderAsync(int userId, CreateOrderDto createOrderDto)
    {
        try
        {
            var validator = new CreateOrderDtoValidator();
            var validationResult = await validator.ValidateAsync(createOrderDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<OrderDto>.ErrorResponse("Validation failed", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            var cart = await _cartRepository.GetByUserIdAsync(userId);
            if (cart == null || !cart.CartItems.Any())
            {
                return ApiResponse<OrderDto>.ErrorResponse("Cart is empty");
            }

            var orderNumber = $"ORD{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
            var order = new Domain.Entities.Order
            {
                OrderNumber = orderNumber,
                UserId = userId,
                Status = OrderStatus.Pending,
                ShippingAddress = createOrderDto.ShippingAddress,
                ShippingCity = createOrderDto.ShippingCity,
                ShippingPhone = createOrderDto.ShippingPhone,
                ShippingName = createOrderDto.ShippingName,
                Notes = createOrderDto.Notes,
                PaymentMethod = createOrderDto.PaymentMethod,
                PaymentStatus = "Pending",
                OrderDate = DateTime.UtcNow
            };

            decimal totalAmount = 0;
            foreach (var cartItem in cart.CartItems)
            {
                var product = await _productRepository.GetByIdAsync(cartItem.ProductId);
                if (product == null || product.Stock < cartItem.Quantity)
                {
                    return ApiResponse<OrderDto>.ErrorResponse($"Product {cartItem.ProductId} is not available or insufficient stock");
                }

                var orderItem = new Domain.Entities.OrderItem
                {
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.UnitPrice,
                    DiscountAmount = 0,
                    TotalPrice = cartItem.Quantity * cartItem.UnitPrice,
                    ProductName = product.Name,
                    ProductImageUrl = product.ThumbnailUrl
                };

                order.OrderItems.Add(orderItem);
                totalAmount += orderItem.TotalPrice;

                product.Stock -= cartItem.Quantity;
            }

            order.TotalAmount = totalAmount;
            order.ShippingAmount = totalAmount > 500000 ? 0 : 30000;
            order.FinalAmount = order.TotalAmount + order.ShippingAmount - order.DiscountAmount;

            await _orderRepository.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            cart.CartItems.Clear();
            await _unitOfWork.SaveChangesAsync();

            var orderDto = _mapper.Map<OrderDto>(order);
            _logger.LogInformation("Order created successfully: {OrderNumber}", orderNumber);

            try
            {
                await _emailService.SendOrderConfirmationEmailAsync(
                    order.User.Email,
                    $"{order.User.FirstName} {order.User.LastName}",
                    orderNumber,
                    order.FinalAmount
                );
            }
            catch (Exception emailEx)
            {
                _logger.LogError(emailEx, "Error sending order confirmation email");
            }

            return ApiResponse<OrderDto>.SuccessResponse(orderDto, "Order created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order for user: {UserId}", userId);
            return ApiResponse<OrderDto>.ErrorResponse("An error occurred during order creation");
        }
    }

    public async Task<ApiResponse<OrderDto>> UpdateOrderStatusAsync(int id, UpdateOrderStatusDto updateOrderStatusDto)
    {
        try
        {
            var validator = new UpdateOrderStatusDtoValidator();
            var validationResult = await validator.ValidateAsync(updateOrderStatusDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<OrderDto>.ErrorResponse("Validation failed", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            var order = await _orderRepository.GetWithItemsAsync(id);
            if (order == null)
            {
                return ApiResponse<OrderDto>.ErrorResponse("Order not found");
            }

            order.Status = updateOrderStatusDto.Status;
            order.UpdatedAt = DateTime.UtcNow;

            if (updateOrderStatusDto.Status == OrderStatus.Shipped)
            {
                order.ShippedDate = DateTime.UtcNow;
            }
            else if (updateOrderStatusDto.Status == OrderStatus.Delivered)
            {
                order.DeliveredDate = DateTime.UtcNow;
                order.PaymentStatus = "Paid";
            }

            await _unitOfWork.SaveChangesAsync();

            var orderDto = _mapper.Map<OrderDto>(order);
            _logger.LogInformation("Order status updated: {OrderId}, Status: {Status}", id, updateOrderStatusDto.Status);
            return ApiResponse<OrderDto>.SuccessResponse(orderDto, "Order status updated");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating order status: {OrderId}", id);
            return ApiResponse<OrderDto>.ErrorResponse("An error occurred during order status update");
        }
    }

    public async Task<ApiResponse> DeleteAsync(int id)
    {
        try
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
            {
                return ApiResponse.ErrorResponse("Order not found");
            }

            order.IsDeleted = true;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Order deleted successfully: {OrderId}", id);
            return ApiResponse.SuccessResponse("Order deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting order: {OrderId}", id);
            return ApiResponse.ErrorResponse("An error occurred during order deletion");
        }
    }
}
