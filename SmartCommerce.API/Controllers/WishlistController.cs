using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;
using SmartCommerce.Application.Interfaces;

namespace SmartCommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WishlistController : ControllerBase
{
    private readonly IWishlistService _wishlistService;

    public WishlistController(IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        return int.Parse(userIdClaim!.Value);
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<WishlistDto>>>> GetWishlist()
    {
        var userId = GetCurrentUserId();
        var result = await _wishlistService.GetWishlistAsync(userId);
        return Ok(result);
    }

    [HttpPost("add")]
    public async Task<ActionResult<ApiResponse<WishlistDto>>> AddToWishlist([FromBody] AddToWishlistDto addToWishlistDto)
    {
        var userId = GetCurrentUserId();
        var result = await _wishlistService.AddToWishlistAsync(userId, addToWishlistDto);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    [HttpDelete("remove/{productId}")]
    public async Task<ActionResult<ApiResponse>> RemoveFromWishlist(int productId)
    {
        var userId = GetCurrentUserId();
        var result = await _wishlistService.RemoveFromWishlistAsync(userId, productId);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    [HttpGet("check/{productId}")]
    public async Task<ActionResult<ApiResponse<bool>>> IsInWishlist(int productId)
    {
        var userId = GetCurrentUserId();
        var result = await _wishlistService.IsInWishlistAsync(userId, productId);
        return Ok(result);
    }
}
