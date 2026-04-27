using System;
using RedisProject.Entities;

namespace RedisProject.Interfaces;

public interface ICartRepository
{
    Task<Cart?> GetCartAsync(string userId, CancellationToken cancellationToken = default);
    Task SaveCartAsync(Cart cart, CancellationToken cancellationToken = default);
}
