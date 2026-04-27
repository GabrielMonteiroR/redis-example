using System.Text.Json.Serialization;

namespace RedisProject.Entities;

public class CartItem
{
    public int ProductId { get; private set; } 
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    // O [JsonConstructor] diz ao .NET: "Use este construtor quando ler do Redis"
    [JsonConstructor]
    public CartItem(int productId, int quantity, decimal unitPrice)
    {
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public void AddQuantity(int amount) => Quantity += amount;
}