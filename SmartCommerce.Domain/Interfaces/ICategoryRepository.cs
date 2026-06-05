using SmartCommerce.Domain.Entities;

namespace SmartCommerce.Domain.Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    Task<IEnumerable<Category>> GetActiveCategoriesAsync();
    Task<Category?> GetWithProductsAsync(int categoryId);
}
