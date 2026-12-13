namespace StockFlow.Domain;

public class Inventory
{
    private readonly Dictionary<Guid, Quantity> _reservations = new();

    public Guid ProductId { get; }
    public Quantity Quantity { get; private set; }

    public Quantity ReservedQuantity =>
        new Quantity(_reservations.Values.Sum(quantity => quantity.Value));
    public Quantity AvailableQuantity => Quantity.Subtract(ReservedQuantity);

    public Inventory(Guid productId, Quantity quantity)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("El producto debe tener un ID válido.", nameof(productId));

        ArgumentNullException.ThrowIfNull(quantity);

        ProductId = productId;
        Quantity = quantity;
    }

    public void Reserve(Guid orderId, Quantity quantity)
    {
        ValidateOrderId(orderId);
        if (_reservations.ContainsKey(orderId))
            throw new InvalidOperationException("El pedido ya tiene una reserva.");

        if (quantity.Value > AvailableQuantity.Value)
            throw new InvalidOperationException("No hay suficientes existencias disponibles.");

        _reservations.Add(orderId, quantity);
    }

    public void Release(Guid orderId)
    {
        ValidateOrderId(orderId);

        if (!_reservations.Remove(orderId))
            throw new InvalidOperationException("El pedido no tiene una reserva.");
    }

    public Quantity GetReservedQuantity(Guid orderId)
    {
        ValidateOrderId(orderId);

        return _reservations.GetValueOrDefault(orderId) ?? Quantity.Zero;
    }

    public void AddStock(Quantity quantity)
    {
        ValidatePositiveQuantity(quantity);

        Quantity = Quantity.Add(quantity);
    }

    public void RemoveStock(Quantity quantity)
    {
        if (quantity.Value > AvailableQuantity.Value)
            throw new InvalidOperationException("No se pueden retirar unidades reservadas.");

        Quantity = Quantity.Subtract(quantity);
    }

    public void ShipReservedStock(Guid orderId)
    {
        ValidateOrderId(orderId);

        if (!_reservations.TryGetValue(orderId, out var reservedQuantity))
        {
            throw new InvalidOperationException("El pedido no tiene unidades reservadas.");
        }

        Quantity = Quantity.Subtract(reservedQuantity);

        _reservations.Remove(orderId);
    }

    private static void ValidateOrderId(Guid orderId)
    {
        if (orderId == Guid.Empty)
            throw new ArgumentException("El pedido debe tener un ID válido.", nameof(orderId));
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
