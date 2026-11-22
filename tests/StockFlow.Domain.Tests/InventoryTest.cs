namespace StockFlow.Domain.Tests;

public class InventoryTest
{
    [Fact]
    public void ReserveStock_WhenEnoughStock_UpdatesAvailability()
    {
        // Arrange
        var inventory = new Inventory(Guid.NewGuid(), 10);
        var orderId = Guid.NewGuid();

        // Act
        inventory.Reserve(orderId, 7);

        // Assert
        Assert.Equal(10, inventory.Quantity);
        Assert.Equal(7, inventory.ReservedQuantity);
        Assert.Equal(3, inventory.AvailableQuantity);
        Assert.Equal(7, inventory.GetReservedQuantity(orderId));
    }

    [Fact]
    public void ReserveStock_WhenInsufficientStock_Throws()
    {
        // Arrange
        var inventory = new Inventory(Guid.NewGuid(), 10);
        var existingOrderId = Guid.NewGuid();
        var newOrderId = Guid.NewGuid();

        inventory.Reserve(existingOrderId, 7);

        // Act
        var action = () => inventory.Reserve(newOrderId, 5);

        // Assert
        Assert.Throws<InvalidOperationException>(action);

        Assert.Equal(10, inventory.Quantity);
        Assert.Equal(7, inventory.ReservedQuantity);
        Assert.Equal(3, inventory.AvailableQuantity);
        Assert.Equal(7, inventory.GetReservedQuantity(existingOrderId));
        Assert.Equal(0, inventory.GetReservedQuantity(newOrderId));
    }
}
