using Microsoft.EntityFrameworkCore;
using SmartCommerce.Domain.Entities;
using SmartCommerce.Domain.Interfaces;
using SmartCommerce.Infrastructure.Data;

namespace SmartCommerce.Infrastructure.Repositories;

public class WishlistRepository : Repository<Wishlist>, IWishlistRepository
{
    public WishlistRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Wishlist>> GetByUserIdAsync(int userId)
    {
        return await _dbSet
            .Include(w => w.Product)
            .Where(w => w.UserId == userId && !w.IsDeleted)
            .OrderByDescending(w => w.AddedAt)
            .ToListAsync();
    }

    public async Task<Wishlist?> GetByUserAndProductAsync(int userId, int productId)
    {
        return await _dbSet
            .Include(w => w.Product)
            .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId && !w.IsDeleted);
    }
}
