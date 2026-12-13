using StockFlow.Domain;

namespace StockFlow.Application;

public sealed class OrderConfirmationService
{
    public void Confirm(Order order, IReadOnlyCollection<Inventory> inventories)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(inventories);

        if (order.Status != OrderStatus.Draft)
            throw new InvalidOperationException("El pedido debe estar en Draft.");

        _ = order.GetTotal();

        var inventoryByProduct = new Dictionary<Guid, Inventory>();

        foreach (var inventory in inventories)
        {
            ArgumentNullException.ThrowIfNull(inventory);

            if (!inventoryByProduct.TryAdd(inventory.ProductId, inventory))
            {
                throw new InvalidOperationException("Existen inventarios duplicados.");
            }
        }

        var requirements = new List<(Inventory Inventory, Quantity Quantity)>();

        foreach (var line in order.Lines)
        {
            if (!inventoryByProduct.TryGetValue(line.ProductId, out var inventory))
            {
                throw new InvalidOperationException("No existe inventario para el producto.");
            }

            if (inventory.GetReservedQuantity(order.Id).Value > Quantity.Zero.Value)
                throw new InvalidOperationException("El pedido ya tiene una reserva.");

            if (inventory.AvailableQuantity.Value < line.Quantity.Value)
                throw new InvalidOperationException("Existencias insuficientes.");

            requirements.Add((inventory, line.Quantity));
        }

        var reservedInventories = new List<Inventory>();

        try
        {
            foreach (var (inventory, quantity) in requirements)
            {
                inventory.Reserve(order.Id, quantity);
                reservedInventories.Add(inventory);
            }

            order.Confirm();
        }
        catch
        {
            // Compensación de las reservas creadas
            // durante esta operación.
            foreach (var inventory in reservedInventories)
                inventory.Release(order.Id);

            throw;
        }
    }
}
