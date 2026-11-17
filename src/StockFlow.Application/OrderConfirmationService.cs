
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

        if (order.Lines.Count == 0)
            throw new InvalidOperationException("No se puede confirmar un pedido vacío.");
        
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
    
        var requirements = new List<(Inventory Inventory, int Quantity)>();    
        
        foreach (var line in order.Lines)
        {
            if (!inventoryByProduct.TryGetValue(line.ProductId, out var inventory))
            {
                throw new InvalidOperationException("El producto no tiene inventario.");
            }

            if (inventory.Quantity < line.Quantity)
            {
                throw new InvalidOperationException("No hay existencias suficientes.");
            }
            
            requirements.Add((inventory, line.Quantity));
        }
        
        var reserved = new List<(Inventory Inventory, int Quantity)>();
        
        try
        {
            foreach (var (inventory, quantity) in requirements)
            {
                inventory.ReserveStock(quantity);
                reserved.Add((inventory, quantity));
            }

            order.Confirm();
        }
        catch
        {
            // Compensación básica en memoria.
            foreach (var (inventory, quantity) in reserved)
                inventory.ReleaseStock(quantity);

            throw;
        }
    }
}

