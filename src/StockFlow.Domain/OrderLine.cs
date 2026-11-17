namespace StockFlow.Domain;

public sealed record OrderLine
{
    public Guid ProductId { get; }
    public Money UnitPrice { get; }
    public int Quantity { get; }
    
    public Money Subtotal => new Money(UnitPrice.Amount *  Quantity, UnitPrice.Currency);

    public OrderLine(Guid productId, Money unitPrice, int quantity)
    {
        ValidateProductId(productId);
        ArgumentNullException.ThrowIfNull(unitPrice);
        ValidateQuantity(quantity);
        
        ProductId = productId;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }
    
    private void ValidateProductId(Guid productId)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("El producto debe tener un ID válido.", nameof(productId));
    }

    private void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity),"La cantidad debe ser positiva.");
    }
}