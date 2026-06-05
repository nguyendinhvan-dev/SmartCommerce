using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;
using SmartCommerce.Application.Interfaces;
using SmartCommerce.Domain.Interfaces;

namespace SmartCommerce.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<ProductService> logger)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponse<ProductDto>> GetByIdAsync(int id)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return ApiResponse<ProductDto>.ErrorResponse("Product not found");
            }

            var productDto = _mapper.Map<ProductDto>(product);
            return ApiResponse<ProductDto>.SuccessResponse(productDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting product by id: {ProductId}", id);
            return ApiResponse<ProductDto>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<IEnumerable<ProductDto>>> GetAllAsync()
    {
        try
        {
            var products = await _productRepository.GetAllAsync();
            var productDtos = _mapper.Map<IEnumerable<ProductDto>>(products);
            return ApiResponse<IEnumerable<ProductDto>>.SuccessResponse(productDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all products");
            return ApiResponse<IEnumerable<ProductDto>>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<IEnumerable<ProductDto>>> GetByCategoryAsync(int categoryId)
    {
        try
        {
            var products = await _productRepository.GetByCategoryAsync(categoryId);
            var productDtos = _mapper.Map<IEnumerable<ProductDto>>(products);
            return ApiResponse<IEnumerable<ProductDto>>.SuccessResponse(productDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting products by category: {CategoryId}", categoryId);
            return ApiResponse<IEnumerable<ProductDto>>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<IEnumerable<ProductDto>>> GetFeaturedProductsAsync()
    {
        try
        {
            var products = await _productRepository.GetFeaturedProductsAsync();
            var productDtos = _mapper.Map<IEnumerable<ProductDto>>(products);
            return ApiResponse<IEnumerable<ProductDto>>.SuccessResponse(productDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting featured products");
            return ApiResponse<IEnumerable<ProductDto>>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<IEnumerable<ProductDto>>> SearchProductsAsync(string searchTerm)
    {
        try
        {
            var products = await _productRepository.SearchProductsAsync(searchTerm);
            var productDtos = _mapper.Map<IEnumerable<ProductDto>>(products);
            return ApiResponse<IEnumerable<ProductDto>>.SuccessResponse(productDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching products: {SearchTerm}", searchTerm);
            return ApiResponse<IEnumerable<ProductDto>>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<ProductDto>> CreateAsync(CreateProductDto productDto)
    {
        try
        {
            var validator = new CreateProductDtoValidator();
            var validationResult = await validator.ValidateAsync(productDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<ProductDto>.ErrorResponse("Validation failed", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            var category = await _categoryRepository.GetByIdAsync(productDto.CategoryId);
            if (category == null)
            {
                return ApiResponse<ProductDto>.ErrorResponse("Category not found");
            }

            var product = _mapper.Map<Domain.Entities.Product>(productDto);
            product.IsActive = true;

            await _productRepository.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            var createdProductDto = _mapper.Map<ProductDto>(product);
            _logger.LogInformation("Product created successfully: {ProductId}", product.Id);
            return ApiResponse<ProductDto>.SuccessResponse(createdProductDto, "Product created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product");
            return ApiResponse<ProductDto>.ErrorResponse("An error occurred during product creation");
        }
    }

    public async Task<ApiResponse<ProductDto>> UpdateAsync(int id, UpdateProductDto productDto)
    {
        try
        {
            var validator = new UpdateProductDtoValidator();
            var validationResult = await validator.ValidateAsync(productDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<ProductDto>.ErrorResponse("Validation failed", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return ApiResponse<ProductDto>.ErrorResponse("Product not found");
            }

            var category = await _categoryRepository.GetByIdAsync(productDto.CategoryId);
            if (category == null)
            {
                return ApiResponse<ProductDto>.ErrorResponse("Category not found");
            }

            _mapper.Map(productDto, product);
            product.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            var updatedProductDto = _mapper.Map<ProductDto>(product);
            _logger.LogInformation("Product updated successfully: {ProductId}", product.Id);
            return ApiResponse<ProductDto>.SuccessResponse(updatedProductDto, "Product updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product: {ProductId}", id);
            return ApiResponse<ProductDto>.ErrorResponse("An error occurred during product update");
        }
    }

    public async Task<ApiResponse> DeleteAsync(int id)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return ApiResponse.ErrorResponse("Product not found");
            }

            product.IsDeleted = true;
            product.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Product deleted successfully: {ProductId}", id);
            return ApiResponse.SuccessResponse("Product deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting product: {ProductId}", id);
            return ApiResponse.ErrorResponse("An error occurred during product deletion");
        }
    }
}
