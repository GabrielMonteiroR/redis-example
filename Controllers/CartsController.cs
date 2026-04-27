using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RedisProject.Services;

namespace RedisProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartsController(CartService cartService) : ControllerBase
{
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetCart(string userId, CancellationToken ct)
    {
        var cart = await cartService.GetCartAsync(userId, ct);
        return Ok(cart);
    }

    [HttpPost("{userId}/items")]
    public async Task<IActionResult> AddItem(string userId, [FromBody] AddCartItemDto request, CancellationToken ct)
    {
        await cartService.AddItemToCartAsync(userId, request.ProductId, request.Quantity, ct);
        return NoContent();
    }

    [HttpDelete("{userId}/items/{productId}")]
    public async Task<IActionResult> RemoveItem(string userId, int productId, CancellationToken ct)
    {
        await cartService.RemoveItemFromCartAsync(userId, productId, ct);
        return NoContent();
    }
}

public record AddCartItemDto(Guid ProductId, int Quantity);
