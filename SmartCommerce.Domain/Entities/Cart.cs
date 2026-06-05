namespace SmartCommerce.Domain.Entities;

public class Cart : BaseEntity
{
    public int UserId { get; set; }
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
}
