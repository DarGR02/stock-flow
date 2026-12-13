namespace StockFlow.Domain;

public class Inventory
{
    private readonly Dictionary<Guid, int> _reservations = new();

    public Guid ProductId { get; }
    public int Quantity { get; private set; }

    public int ReservedQuantity => _reservations.Values.Sum();

    public int AvailableQuantity => Quantity - ReservedQuantity;

    public Inventory(Guid productId, int quantity)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException(
                "El producto debe tener un ID válido.",
                nameof(productId));

        if (quantity < 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity));

        ProductId = productId;
        Quantity = quantity;
    }

    public void Reserve(Guid orderId, int quantity)
    {
        ValidateOrderId(orderId);
        ValidatePositiveQuantity(quantity);
        if (_reservations.ContainsKey(orderId))
            throw new InvalidOperationException(
                "El pedido ya tiene una reserva.");

        if (quantity > AvailableQuantity)
            throw new InvalidOperationException(
                "No hay suficientes existencias disponibles.");

        _reservations.Add(orderId, quantity);
    }

    public void Release(Guid orderId)
    {
        ValidateOrderId(orderId);

        if (!_reservations.Remove(orderId))
            throw new InvalidOperationException(
                "El pedido no tiene una reserva.");
    }

    public int GetReservedQuantity(Guid orderId)
    {
        ValidateOrderId(orderId);

        return _reservations.GetValueOrDefault(orderId);
    }

    public void AddStock(int quantity)
    {
        ValidatePositiveQuantity(quantity);

        Quantity = checked(Quantity + quantity);
    }

    public void RemoveStock(int quantity)
    {
        ValidatePositiveQuantity(quantity);

        if (quantity > AvailableQuantity)
            throw new InvalidOperationException(
                "No se pueden retirar unidades reservadas.");

        Quantity -= quantity;
    }
    
    public void ShipReservedStock(Guid orderId)
    {
        ValidateOrderId(orderId);

        if (!_reservations.TryGetValue(
                orderId, out var reservedQuantity))
        {
            throw new InvalidOperationException(
                "El pedido no tiene unidades reservadas.");
        }

        Quantity -= reservedQuantity;

        _reservations.Remove(orderId);
    }


    private static void ValidateOrderId(Guid orderId)
    {
        if (orderId == Guid.Empty)
            throw new ArgumentException(
                "El pedido debe tener un ID válido.",
                nameof(orderId));
    }

    private static void ValidatePositiveQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "La cantidad debe ser positiva.");
    }
}
