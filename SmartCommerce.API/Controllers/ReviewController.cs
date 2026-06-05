using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;
using SmartCommerce.Application.Interfaces;

namespace SmartCommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        return int.Parse(userIdClaim!.Value);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ReviewDto>>> GetById(int id)
    {
        var result = await _reviewService.GetByIdAsync(id);
        if (!result.Success)
        {
            return NotFound(result);
        }
        return Ok(result);
    }

    [HttpGet("product/{productId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ReviewDto>>>> GetByProduct(int productId)
    {
        var result = await _reviewService.GetByProductIdAsync(productId);
        return Ok(result);
    }

    [HttpGet("my-reviews")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<IEnumerable<ReviewDto>>>> GetMyReviews()
    {
        var userId = GetCurrentUserId();
        var result = await _reviewService.GetByUserIdAsync(userId);
        return Ok(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ApiResponse<ReviewDto>>> CreateReview([FromBody] CreateReviewDto createReviewDto)
    {
        var userId = GetCurrentUserId();
        var result = await _reviewService.CreateReviewAsync(userId, createReviewDto);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result);
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<ReviewDto>>> UpdateReview(int id, [FromBody] UpdateReviewDto updateReviewDto)
    {
        var userId = GetCurrentUserId();
        var result = await _reviewService.UpdateReviewAsync(id, userId, updateReviewDto);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse>> Delete(int id)
    {
        var userId = GetCurrentUserId();
        var result = await _reviewService.DeleteAsync(id, userId);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }
}
