using SmartCommerce.Domain.Entities;

namespace SmartCommerce.Domain.Interfaces;

public interface ICartRepository : IRepository<Cart>
{
    Task<Cart?> GetByUserIdAsync(int userId);
    Task<Cart?> GetWithItemsAsync(int cartId);
}
