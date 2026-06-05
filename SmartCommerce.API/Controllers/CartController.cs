using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCommerce.Application.Common;
using SmartCommerce.Application.DTOs;
using SmartCommerce.Application.Interfaces;

namespace SmartCommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        return int.Parse(userIdClaim!.Value);
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<CartDto>>> GetCart()
    {
        var userId = GetCurrentUserId();
        var result = await _cartService.GetCartAsync(userId);
        return Ok(result);
    }

    [HttpPost("add")]
    public async Task<ActionResult<ApiResponse<CartDto>>> AddToCart([FromBody] AddToCartDto addToCartDto)
    {
        var userId = GetCurrentUserId();
        var result = await _cartService.AddToCartAsync(userId, addToCartDto);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    [HttpPut("update")]
    public async Task<ActionResult<ApiResponse<CartDto>>> UpdateCartItem([FromBody] UpdateCartItemDto updateCartItemDto)
    {
        var userId = GetCurrentUserId();
        var result = await _cartService.UpdateCartItemAsync(userId, updateCartItemDto);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    [HttpDelete("remove/{cartItemId}")]
    public async Task<ActionResult<ApiResponse<CartDto>>> RemoveFromCart(int cartItemId)
    {
        var userId = GetCurrentUserId();
        var result = await _cartService.RemoveFromCartAsync(userId, cartItemId);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    [HttpDelete("clear")]
    public async Task<ActionResult<ApiResponse>> ClearCart()
    {
        var userId = GetCurrentUserId();
        var result = await _cartService.ClearCartAsync(userId);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }
}
