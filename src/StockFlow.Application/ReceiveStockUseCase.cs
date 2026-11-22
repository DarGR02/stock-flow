using StockFlow.Domain;

namespace StockFlow.Application;

public sealed class ReceiveStockUseCase
{
    public void Execute(
        Product product,
        Inventory inventory,
        int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentNullException.ThrowIfNull(inventory);

        if (product.Id != inventory.ProductId)
            throw new InvalidOperationException(
                "El inventario no pertenece al producto.");

        if (!product.IsActive)
            throw new InvalidOperationException(
                "No se pueden recibir existencias " +
                "de un producto desactivado.");

        inventory.AddStock(quantity);
    }
}