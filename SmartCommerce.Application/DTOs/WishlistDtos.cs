namespace SmartCommerce.Application.DTOs;

public class WishlistDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImageUrl { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public DateTime AddedAt { get; set; }
}

public class AddToWishlistDto
{
    public int ProductId { get; set; }
}
