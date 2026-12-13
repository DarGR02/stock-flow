namespace StockFlow.Domain;

public sealed record OrderLine
{
    public Guid ProductId { get; }
    public Money UnitPrice { get; }
    public Quantity Quantity { get; }

    public Money Subtotal => new Money(UnitPrice.Amount * Quantity.Value, UnitPrice.Currency);

    public OrderLine(Guid productId, Money unitPrice, Quantity quantity)
    {
        ValidateProductId(productId);
        ValidatePositiveQuantity(quantity);
        ArgumentNullException.ThrowIfNull(unitPrice);

        ProductId = productId;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    private void ValidateProductId(Guid productId)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("El producto debe tener un ID válido.", nameof(productId));
    }

    private static void ValidatePositiveQuantity(Quantity quantity)
    {
        ArgumentNullException.ThrowIfNull(quantity);

        if (quantity == Quantity.Zero)
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "La cantidad debe ser positiva."
            );
    }
}
