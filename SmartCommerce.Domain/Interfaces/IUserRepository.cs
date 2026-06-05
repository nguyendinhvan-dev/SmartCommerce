using SmartCommerce.Domain.Entities;

namespace SmartCommerce.Domain.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByEmailWithPasswordAsync(string email);
    Task<bool> EmailExistsAsync(string email);
}
