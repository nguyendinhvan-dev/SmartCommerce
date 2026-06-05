using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;
using SmartCommerce.Application.Interfaces;
using SmartCommerce.Domain.Interfaces;

namespace SmartCommerce.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IProductRepository _productRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ReviewService> _logger;

    public ReviewService(
        IReviewRepository reviewRepository,
        IProductRepository productRepository,
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<ReviewService> logger)
    {
        _reviewRepository = reviewRepository;
        _productRepository = productRepository;
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponse<ReviewDto>> GetByIdAsync(int id)
    {
        try
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null)
            {
                return ApiResponse<ReviewDto>.ErrorResponse("Review not found");
            }

            var reviewDto = _mapper.Map<ReviewDto>(review);
            return ApiResponse<ReviewDto>.SuccessResponse(reviewDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting review by id: {ReviewId}", id);
            return ApiResponse<ReviewDto>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<IEnumerable<ReviewDto>>> GetByProductIdAsync(int productId)
    {
        try
        {
            var reviews = await _reviewRepository.GetByProductIdAsync(productId);
            var reviewDtos = _mapper.Map<IEnumerable<ReviewDto>>(reviews);
            return ApiResponse<IEnumerable<ReviewDto>>.SuccessResponse(reviewDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting reviews for product: {ProductId}", productId);
            return ApiResponse<IEnumerable<ReviewDto>>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<IEnumerable<ReviewDto>>> GetByUserIdAsync(int userId)
    {
        try
        {
            var reviews = await _reviewRepository.GetByUserIdAsync(userId);
            var reviewDtos = _mapper.Map<IEnumerable<ReviewDto>>(reviews);
            return ApiResponse<IEnumerable<ReviewDto>>.SuccessResponse(reviewDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting reviews for user: {UserId}", userId);
            return ApiResponse<IEnumerable<ReviewDto>>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<ReviewDto>> CreateReviewAsync(int userId, CreateReviewDto createReviewDto)
    {
        try
        {
            var validator = new CreateReviewDtoValidator();
            var validationResult = await validator.ValidateAsync(createReviewDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<ReviewDto>.ErrorResponse("Validation failed", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            var product = await _productRepository.GetByIdAsync(createReviewDto.ProductId);
            if (product == null)
            {
                return ApiResponse<ReviewDto>.ErrorResponse("Product not found");
            }

            var existingReview = await _reviewRepository.GetByUserAndProductAsync(userId, createReviewDto.ProductId);
            if (existingReview != null)
            {
                return ApiResponse<ReviewDto>.ErrorResponse("You have already reviewed this product");
            }

            var userOrders = await _orderRepository.GetByUserIdAsync(userId);
            var isVerifiedPurchase = userOrders.Any(o => o.OrderItems.Any(oi => oi.ProductId == createReviewDto.ProductId));

            var review = new Domain.Entities.Review
            {
                UserId = userId,
                ProductId = createReviewDto.ProductId,
                Rating = createReviewDto.Rating,
                Title = createReviewDto.Title,
                Comment = createReviewDto.Comment,
                IsVerifiedPurchase = isVerifiedPurchase
            };

            await _reviewRepository.AddAsync(review);
            await _unitOfWork.SaveChangesAsync();

            await UpdateProductRatingAsync(createReviewDto.ProductId);

            var reviewDto = _mapper.Map<ReviewDto>(review);
            _logger.LogInformation("Review created for product: {ProductId} by user: {UserId}", createReviewDto.ProductId, userId);
            return ApiResponse<ReviewDto>.SuccessResponse(reviewDto, "Review created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating review for product: {ProductId}", createReviewDto.ProductId);
            return ApiResponse<ReviewDto>.ErrorResponse("An error occurred during review creation");
        }
    }

    public async Task<ApiResponse<ReviewDto>> UpdateReviewAsync(int id, int userId, UpdateReviewDto updateReviewDto)
    {
        try
        {
            var validator = new UpdateReviewDtoValidator();
            var validationResult = await validator.ValidateAsync(updateReviewDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<ReviewDto>.ErrorResponse("Validation failed", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null)
            {
                return ApiResponse<ReviewDto>.ErrorResponse("Review not found");
            }

            if (review.UserId != userId)
            {
                return ApiResponse<ReviewDto>.ErrorResponse("You are not authorized to update this review");
            }

            review.Rating = updateReviewDto.Rating;
            review.Title = updateReviewDto.Title;
            review.Comment = updateReviewDto.Comment;
            review.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            await UpdateProductRatingAsync(review.ProductId);

            var reviewDto = _mapper.Map<ReviewDto>(review);
            _logger.LogInformation("Review updated: {ReviewId}", id);
            return ApiResponse<ReviewDto>.SuccessResponse(reviewDto, "Review updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating review: {ReviewId}", id);
            return ApiResponse<ReviewDto>.ErrorResponse("An error occurred during review update");
        }
    }

    public async Task<ApiResponse> DeleteAsync(int id, int userId)
    {
        try
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null)
            {
                return ApiResponse.ErrorResponse("Review not found");
            }

            if (review.UserId != userId)
            {
                return ApiResponse.ErrorResponse("You are not authorized to delete this review");
            }

            await _reviewRepository.DeleteAsync(review);
            await _unitOfWork.SaveChangesAsync();

            await UpdateProductRatingAsync(review.ProductId);

            _logger.LogInformation("Review deleted: {ReviewId}", id);
            return ApiResponse.SuccessResponse("Review deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting review: {ReviewId}", id);
            return ApiResponse.ErrorResponse("An error occurred during review deletion");
        }
    }

    private async Task UpdateProductRatingAsync(int productId)
    {
        var reviews = await _reviewRepository.GetByProductIdAsync(productId);
        var product = await _productRepository.GetByIdAsync(productId);

        if (product != null && reviews.Any())
        {
            product.AverageRating = (decimal)reviews.Average(r => r.Rating);
            product.ReviewCount = reviews.Count();
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
