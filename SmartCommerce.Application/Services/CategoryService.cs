using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;
using SmartCommerce.Application.Interfaces;
using SmartCommerce.Domain.Interfaces;

namespace SmartCommerce.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<CategoryService> logger)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ApiResponse<CategoryDto>> GetByIdAsync(int id)
    {
        try
        {
            var category = await _categoryRepository.GetWithProductsAsync(id);
            if (category == null)
            {
                return ApiResponse<CategoryDto>.ErrorResponse("Category not found");
            }

            var categoryDto = _mapper.Map<CategoryDto>(category);
            categoryDto.ProductCount = category.Products.Count;
            return ApiResponse<CategoryDto>.SuccessResponse(categoryDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting category by id: {CategoryId}", id);
            return ApiResponse<CategoryDto>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<IEnumerable<CategoryDto>>> GetAllAsync()
    {
        try
        {
            var categories = await _categoryRepository.GetAllAsync();
            var categoryDtos = _mapper.Map<IEnumerable<CategoryDto>>(categories);
            return ApiResponse<IEnumerable<CategoryDto>>.SuccessResponse(categoryDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all categories");
            return ApiResponse<IEnumerable<CategoryDto>>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<IEnumerable<CategoryDto>>> GetActiveCategoriesAsync()
    {
        try
        {
            var categories = await _categoryRepository.GetActiveCategoriesAsync();
            var categoryDtos = _mapper.Map<IEnumerable<CategoryDto>>(categories);
            return ApiResponse<IEnumerable<CategoryDto>>.SuccessResponse(categoryDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting active categories");
            return ApiResponse<IEnumerable<CategoryDto>>.ErrorResponse("An error occurred");
        }
    }

    public async Task<ApiResponse<CategoryDto>> CreateAsync(CreateCategoryDto categoryDto)
    {
        try
        {
            var validator = new CreateCategoryDtoValidator();
            var validationResult = await validator.ValidateAsync(categoryDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<CategoryDto>.ErrorResponse("Validation failed", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            var category = _mapper.Map<Domain.Entities.Category>(categoryDto);
            category.IsActive = true;

            await _categoryRepository.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();

            var createdCategoryDto = _mapper.Map<CategoryDto>(category);
            _logger.LogInformation("Category created successfully: {CategoryId}", category.Id);
            return ApiResponse<CategoryDto>.SuccessResponse(createdCategoryDto, "Category created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating category");
            return ApiResponse<CategoryDto>.ErrorResponse("An error occurred during category creation");
        }
    }

    public async Task<ApiResponse<CategoryDto>> UpdateAsync(int id, UpdateCategoryDto categoryDto)
    {
        try
        {
            var validator = new UpdateCategoryDtoValidator();
            var validationResult = await validator.ValidateAsync(categoryDto);
            if (!validationResult.IsValid)
            {
                return ApiResponse<CategoryDto>.ErrorResponse("Validation failed", validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return ApiResponse<CategoryDto>.ErrorResponse("Category not found");
            }

            _mapper.Map(categoryDto, category);
            category.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            var updatedCategoryDto = _mapper.Map<CategoryDto>(category);
            _logger.LogInformation("Category updated successfully: {CategoryId}", category.Id);
            return ApiResponse<CategoryDto>.SuccessResponse(updatedCategoryDto, "Category updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating category: {CategoryId}", id);
            return ApiResponse<CategoryDto>.ErrorResponse("An error occurred during category update");
        }
    }

    public async Task<ApiResponse> DeleteAsync(int id)
    {
        try
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return ApiResponse.ErrorResponse("Category not found");
            }

            category.IsDeleted = true;
            category.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Category deleted successfully: {CategoryId}", id);
            return ApiResponse.SuccessResponse("Category deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting category: {CategoryId}", id);
            return ApiResponse.ErrorResponse("An error occurred during category deletion");
        }
    }
}
