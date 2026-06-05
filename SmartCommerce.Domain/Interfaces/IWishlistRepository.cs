using SmartCommerce.Domain.Entities;

namespace SmartCommerce.Domain.Interfaces;

public interface IWishlistRepository : IRepository<Wishlist>
{
    Task<IEnumerable<Wishlist>> GetByUserIdAsync(int userId);
    Task<Wishlist?> GetByUserAndProductAsync(int userId, int productId);
}
