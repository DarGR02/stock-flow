namespace StockFlow.Domain;

public class Inventory
{
    public Guid ProductId { get; }
    public int Quantity { get; private set; }
    public int ReservedQuantity { get; private set; }
    public int AvailableQuantity => Quantity - ReservedQuantity;

    public Inventory(Guid productId, int quantity)
    {
        ValidateProductId(productId);
        ValidatePositiveQuantity(quantity);

        ProductId = productId;
        Quantity = quantity;
    }
    
    public void ReserveStock(int quantity)
    {
        ValidatePositiveQuantity(quantity);
        EnsureSufficientStock(quantity);

        ReservedQuantity = checked(ReservedQuantity + quantity);
    }
    
    public void ReleaseStock(int quantity)
    {
        ValidatePositiveQuantity(quantity);

        if (quantity > ReservedQuantity)
            throw new InvalidOperationException("No se pueden liberar más unidades " + "de las reservadas.");

        ReservedQuantity -= quantity;
    }

    public void AddStock(int quantity)
    {
        ValidatePositiveQuantity(quantity);
        Quantity = checked(Quantity + quantity);
    }

    public void RemoveStock(int quantity)
    {
        ValidatePositiveQuantity(quantity);
        EnsureSufficientStock(quantity);
        Quantity -= quantity;
    }

    private void ValidateProductId(Guid productId)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("El producto debe tener un ID válido.", nameof(productId));
    }

    private static void ValidatePositiveQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "La cantidad debe ser positiva.");
    }

    private void EnsureSufficientStock(int quantity)
    {
        if (quantity > AvailableQuantity)
            throw new InvalidOperationException("No hay suficientes unidades disponibles.");
    }
}
