using SmartCommerce.Domain.Entities;

namespace SmartCommerce.Domain.Interfaces;

public interface IReviewRepository : IRepository<Review>
{
    Task<IEnumerable<Review>> GetByProductIdAsync(int productId);
    Task<IEnumerable<Review>> GetByUserIdAsync(int userId);
    Task<Review?> GetByUserAndProductAsync(int userId, int productId);
}
