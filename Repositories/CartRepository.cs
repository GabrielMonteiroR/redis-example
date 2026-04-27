using System;
using System.Text.Json;
using RedisProject.Entities;
using RedisProject.Interfaces;
using StackExchange.Redis;

namespace RedisProject.Repositories;

public class CartRepository(IConnectionMultiplexer redis) : ICartRepository
{
    private readonly IDatabase _db = redis.GetDatabase();
    private static readonly TimeSpan DefaultExpiration = TimeSpan.FromDays(7);
    
    private static string GetKey(string userId) => $"cart:{userId}";

    public async Task<Cart?> GetCartAsync(string userId, CancellationToken cancellationToken = default)
    {
        var data = await _db.StringGetAsync(GetKey(userId));
        if (data.IsNullOrEmpty) return new Cart(userId); // Retorna um carrinho vazio se não existir

        return JsonSerializer.Deserialize<Cart>(data.ToString(), GetJsonOptions());
    }

    public async Task SaveCartAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(cart, GetJsonOptions());
        // StringSetAsync cria ou atualiza, e renova o TTL
        await _db.StringSetAsync(GetKey(cart.UserId), json, DefaultExpiration);
    }

    private static JsonSerializerOptions GetJsonOptions() => new() 
    { 
        PropertyNameCaseInsensitive = true,
        IncludeFields = true // Necessário para serializar campos privados caso a modelagem exija
    };
}
