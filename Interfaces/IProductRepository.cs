using System;
using RedisProject.Entities;

namespace RedisProject.Interfaces;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
