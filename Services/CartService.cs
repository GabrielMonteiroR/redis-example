using System;
using RedisProject.Entities;
using RedisProject.Interfaces;

namespace RedisProject.Services;

public class CartService(ICartRepository cartRepo, IProductRepository productRepo)
{
    public async Task<Cart> GetCartAsync(string userId, CancellationToken ct)
    {
        return await cartRepo.GetCartAsync(userId, ct) ?? new Cart(userId);
    }

    public async Task AddItemToCartAsync(string userId, Guid productId, int quantity, CancellationToken ct)
    {
        var cart = await GetCartAsync(userId, ct);
        var product = await productRepo.GetByIdAsync(productId, ct) 
            ?? throw new KeyNotFoundException("Produto não encontrado.");

        cart.AddItem(product, quantity);
        await cartRepo.SaveCartAsync(cart, ct);
    }

    public async Task RemoveItemFromCartAsync(string userId, int productId, CancellationToken ct)
    {
        var cart = await GetCartAsync(userId, ct);
        cart.RemoveItem(productId);
        await cartRepo.SaveCartAsync(cart, ct);
    }
}
