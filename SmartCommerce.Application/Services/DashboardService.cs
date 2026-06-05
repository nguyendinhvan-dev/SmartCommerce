using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;
using SmartCommerce.Application.Interfaces;
using SmartCommerce.Domain.Entities;
using SmartCommerce.Domain.Interfaces;

namespace SmartCommerce.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrderRepository _orderRepository;
    private readonly IUserRepository _userRepository;
    private readonly IProductRepository _productRepository;

    public DashboardService(
        IUnitOfWork unitOfWork,
        IOrderRepository orderRepository,
        IUserRepository userRepository,
        IProductRepository productRepository)
    {
        _unitOfWork = unitOfWork;
        _orderRepository = orderRepository;
        _userRepository = userRepository;
        _productRepository = productRepository;
    }

    public async Task<ApiResponse<DashboardStatsDto>> GetDashboardStatsAsync()
    {
        try
        {
            var allOrders = await _orderRepository.GetAllAsync();
            var allUsers = await _userRepository.GetAllAsync();
            var allProducts = await _productRepository.GetAllAsync();

            var today = DateTime.Today;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);
            var startOfYear = new DateTime(today.Year, 1, 1);

            var stats = new DashboardStatsDto
            {
                TotalRevenue = allOrders.Where(o => o.Status == OrderStatus.Delivered).Sum(o => o.TotalAmount),
                TotalOrders = allOrders.Count(),
                TotalUsers = allUsers.Count(),
                TotalProducts = allProducts.Count(),
                PendingOrders = allOrders.Count(o => o.Status == OrderStatus.Pending),
                CompletedOrders = allOrders.Count(o => o.Status == OrderStatus.Delivered),
                TodayRevenue = allOrders
                    .Where(o => o.Status == OrderStatus.Delivered && o.CreatedAt.Date == today)
                    .Sum(o => o.TotalAmount),
                TodayOrders = allOrders.Count(o => o.CreatedAt.Date == today)
            };

            // Revenue by month (last 6 months)
            stats.RevenueByMonth = Enumerable.Range(0, 6)
                .Select(i =>
                {
                    var month = today.AddMonths(-i);
                    var monthOrders = allOrders
                        .Where(o => o.Status == OrderStatus.Delivered &&
                                   o.CreatedAt.Year == month.Year &&
                                   o.CreatedAt.Month == month.Month);

                    return new RevenueByMonthDto
                    {
                        Month = month.ToString("MM/yyyy"),
                        Revenue = monthOrders.Sum(o => o.TotalAmount),
                        Orders = monthOrders.Count()
                    };
                })
                .Reverse()
                .ToList();

            // Top products by revenue
            stats.TopProducts = allProducts
                .Select(p => new
                {
                    Product = p,
                    TotalRevenue = allOrders
                        .Where(o => o.Status == OrderStatus.Delivered)
                        .SelectMany(o => o.OrderItems)
                        .Where(oi => oi.ProductId == p.Id)
                        .Sum(oi => oi.TotalPrice),
                    TotalSold = allOrders
                        .Where(o => o.Status == OrderStatus.Delivered)
                        .SelectMany(o => o.OrderItems)
                        .Where(oi => oi.ProductId == p.Id)
                        .Sum(oi => oi.Quantity)
                })
                .Where(x => x.TotalSold > 0)
                .OrderByDescending(x => x.TotalRevenue)
                .Take(5)
                .Select(x => new TopProductDto
                {
                    Id = x.Product.Id,
                    Name = x.Product.Name,
                    TotalRevenue = x.TotalRevenue,
                    TotalSold = x.TotalSold,
                    ThumbnailUrl = x.Product.ThumbnailUrl
                })
                .ToList();

            // Recent orders
            stats.RecentOrders = allOrders
                .OrderByDescending(o => o.CreatedAt)
                .Take(10)
                .Select(o => new RecentOrderDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = $"{o.User?.FirstName} {o.User?.LastName}",
                    TotalAmount = o.TotalAmount,
                    Status = o.Status.ToString(),
                    CreatedAt = o.CreatedAt
                })
                .ToList();

            return ApiResponse<DashboardStatsDto>.SuccessResponse(stats, "Dashboard stats retrieved successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<DashboardStatsDto>.ErrorResponse($"Error retrieving dashboard stats: {ex.Message}");
        }
    }
}
