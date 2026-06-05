using SmartCommerce.Domain.Entities;

namespace SmartCommerce.Domain.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetByOrderNumberAsync(string orderNumber);
    Task<IEnumerable<Order>> GetByUserIdAsync(int userId);
    Task<Order?> GetWithItemsAsync(int orderId);
    Task<IEnumerable<Order>> GetByStatusAsync(OrderStatus status);
}
