namespace RedisProject.Entities;

public class Cart
{
    public string UserId { get; private set; }
    private readonly List<CartItem> _items = new();
    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();

    // Para concorrência e versionamento (Opcional, mas recomendado)
    public string ETag { get; private set; } = Guid.NewGuid().ToString();

    public Cart(string userId)
    {
        UserId = userId;
    }

    public void AddItem(Product product, int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("A quantidade deve ser maior que zero.");

        var existingItem = _items.FirstOrDefault(i => i.ProductId == product.Id);
        if (existingItem != null)
        {
            existingItem.AddQuantity(quantity);
        }
        else
        {
            _items.Add(new CartItem(product.Id, quantity, product.Price));
        }
        UpdateETag();
    }

    public void RemoveItem(int productId)
    {
        _items.RemoveAll(i => i.ProductId == productId);
        UpdateETag();
    }

    public decimal TotalPrice => _items.Sum(i => i.Quantity * i.UnitPrice);

    private void UpdateETag() => ETag = Guid.NewGuid().ToString();
}