
namespace StockFlow.Domain;

public class Product
{
    public Guid Id { get; }
    public string Name { get; }
    public string Sku { get; }
    public Money Price { get; private set; }
    public bool IsActive { get; private set; }

    public Product(string name, string sku, Money price, bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre es obligatorio.", nameof(name));

        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("El SKU es obligatorio.", nameof(sku));

        ArgumentNullException.ThrowIfNull(price);

        Id = Guid.NewGuid();
        Name = name;
        Sku = sku;
        Price = price;
        IsActive = isActive;
    }

    public void ChangePrice(Money newPrice)
    {
        ArgumentNullException.ThrowIfNull(newPrice);
        Price = newPrice;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
