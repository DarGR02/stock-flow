using StockFlow.Domain;

namespace StockFlow.Application;

public sealed class OrderShipmentService
{
    public void Ship(
        Order order,
        IReadOnlyCollection<Inventory> inventories)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(inventories);

        if (order.Status != OrderStatus.Confirmed)
            throw new InvalidOperationException(
                "El pedido debe estar confirmado.");

        var inventoryByProduct =
            new Dictionary<Guid, Inventory>();

        foreach (var inventory in inventories)
        {
            ArgumentNullException.ThrowIfNull(inventory);

            if (!inventoryByProduct.TryAdd(
                    inventory.ProductId, inventory))
            {
                throw new InvalidOperationException(
                    "Existen inventarios duplicados.");
            }
        }

        var inventoriesToShip = new List<Inventory>();
        
        foreach (var line in order.Lines)
        {
            if (!inventoryByProduct.TryGetValue(
                    line.ProductId, out var inventory))
            {
                throw new InvalidOperationException(
                    "No existe inventario para el producto.");
            }

            if (inventory.GetReservedQuantity(order.Id)
                != line.Quantity)
            {
                throw new InvalidOperationException(
                    "La reserva no coincide con el pedido.");
            }

            inventoriesToShip.Add(inventory);
        }
        
        foreach (var inventory in inventoriesToShip)
        {
            inventory.ShipReservedStock(order.Id);
        }

        order.MarkShipped();
    }
}