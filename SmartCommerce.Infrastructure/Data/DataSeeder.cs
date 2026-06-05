using Microsoft.EntityFrameworkCore;
using SmartCommerce.Domain.Entities;

namespace SmartCommerce.Infrastructure.Data;

public static class DataSeeder
{
    public static void Seed(AppDbContext context)
    {
        // Check if database has been seeded
        if (context.Categories.Any())
        {
            return; // Database has been seeded
        }

        // Seed Categories
        var categories = new List<Category>
        {
            new Category
            {
                Name = "Điện tử",
                Description = "Các sản phẩm điện tử",
                ImageUrl = "/images/categories/electronics.jpg",
                IsActive = true,
                DisplayOrder = 1
            },
            new Category
            {
                Name = "Thời trang",
                Description = "Quần áo và phụ kiện thời trang",
                ImageUrl = "/images/categories/fashion.jpg",
                IsActive = true,
                DisplayOrder = 2
            },
            new Category
            {
                Name = "Nhà cửa",
                Description = "Đồ dùng gia đình và nội thất",
                ImageUrl = "/images/categories/home.jpg",
                IsActive = true,
                DisplayOrder = 3
            },
            new Category
            {
                Name = "Sức khỏe",
                Description = "Sản phẩm chăm sóc sức khỏe",
                ImageUrl = "/images/categories/health.jpg",
                IsActive = true,
                DisplayOrder = 4
            },
            new Category
            {
                Name = "Thể thao",
                Description = "Dụng cụ thể thao và ngoài trời",
                ImageUrl = "/images/categories/sports.jpg",
                IsActive = true,
                DisplayOrder = 5
            }
        };

        context.Categories.AddRange(categories);
        context.SaveChanges();

        // Seed Products
        var products = new List<Product>
        {
            new Product
            {
                Name = "iPhone 15 Pro Max",
                Description = "Điện thoại iPhone 15 Pro Max 256GB",
                Price = 34990000,
                DiscountPrice = 32990000,
                Stock = 50,
                CategoryId = 1,
                ThumbnailUrl = "https://images.unsplash.com/photo-1695048133142-1a20484d2569?w=500",
                ImageUrl = "https://images.unsplash.com/photo-1695048133142-1a20484d2569?w=800",
                IsFeatured = true,
                IsActive = true,
                AverageRating = 4.8m,
                ReviewCount = 125
            },
            new Product
            {
                Name = "MacBook Pro 14 inch",
                Description = "Laptop MacBook Pro M3 14 inch 512GB",
                Price = 49990000,
                DiscountPrice = null,
                Stock = 30,
                CategoryId = 1,
                ThumbnailUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=500",
                ImageUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=800",
                IsFeatured = true,
                IsActive = true,
                AverageRating = 4.9m,
                ReviewCount = 89
            },
            new Product
            {
                Name = "Áo thun nam cao cấp",
                Description = "Áo thun nam cotton 100% chất lượng cao",
                Price = 250000,
                DiscountPrice = 199000,
                Stock = 200,
                CategoryId = 2,
                ThumbnailUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=500",
                ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=800",
                IsFeatured = false,
                IsActive = true,
                AverageRating = 4.5m,
                ReviewCount = 45
            },
            new Product
            {
                Name = "Giày sneaker thể thao",
                Description = "Giày sneaker thể thao nam nữ",
                Price = 850000,
                DiscountPrice = 699000,
                Stock = 100,
                CategoryId = 5,
                ThumbnailUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=500",
                ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=800",
                IsFeatured = true,
                IsActive = true,
                AverageRating = 4.6m,
                ReviewCount = 67
            },
            new Product
            {
                Name = "Bàn làm việc gỗ",
                Description = "Bàn làm việc gỗ tự nhiên hiện đại",
                Price = 2500000,
                DiscountPrice = null,
                Stock = 25,
                CategoryId = 3,
                ThumbnailUrl = "https://images.unsplash.com/photo-1518455027359-f3f8164ba6bd?w=500",
                ImageUrl = "https://images.unsplash.com/photo-1518455027359-f3f8164ba6bd?w=800",
                IsFeatured = false,
                IsActive = true,
                AverageRating = 4.4m,
                ReviewCount = 23
            },
            new Product
            {
                Name = "Ghế văn phòng ergonomics",
                Description = "Ghế văn phòng ergonomics hỗ trợ lưng",
                Price = 3500000,
                DiscountPrice = 2990000,
                Stock = 40,
                CategoryId = 3,
                ThumbnailUrl = "https://images.unsplash.com/photo-1580480055273-228ff5388ef8?w=500",
                ImageUrl = "https://images.unsplash.com/photo-1580480055273-228ff5388ef8?w=800",
                IsFeatured = true,
                IsActive = true,
                AverageRating = 4.7m,
                ReviewCount = 56
            },
            new Product
            {
                Name = "Máy đo huyết áp",
                Description = "Máy đo huyết áp điện tử tại nhà",
                Price = 1200000,
                DiscountPrice = 990000,
                Stock = 80,
                CategoryId = 4,
                ThumbnailUrl = "https://images.unsplash.com/photo-1559757175-5700dde675bc?w=500",
                ImageUrl = "https://images.unsplash.com/photo-1559757175-5700dde675bc?w=800",
                IsFeatured = false,
                IsActive = true,
                AverageRating = 4.3m,
                ReviewCount = 34
            },
            new Product
            {
                Name = "Tai nghe Bluetooth",
                Description = "Tai nghe Bluetooth chống ồn",
                Price = 1800000,
                DiscountPrice = 1490000,
                Stock = 60,
                CategoryId = 1,
                ThumbnailUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=500",
                ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=800",
                IsFeatured = true,
                IsActive = true,
                AverageRating = 4.6m,
                ReviewCount = 78
            }
        };

        context.Products.AddRange(products);
        context.SaveChanges();

        // Seed Admin User
        var adminUser = new User
        {
            Email = "admin@smartcommerce.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            FirstName = "Admin",
            LastName = "User",
            PhoneNumber = "0123456789",
            Role = "Admin",
            IsActive = true
        };

        context.Users.Add(adminUser);
        context.SaveChanges();
    }
}
