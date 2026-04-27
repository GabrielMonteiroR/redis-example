using System;
using Microsoft.EntityFrameworkCore;
using RedisProject.Contexts;
using RedisProject.Entities;
using RedisProject.Interfaces;

namespace RedisProject.Repositories;

public class ProductRepository(AppDbContext dbContext) : IProductRepository
{
    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
}
