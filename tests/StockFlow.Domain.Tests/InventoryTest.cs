namespace StockFlow.Domain.Tests;

public class InventoryTest
{
    [Fact]
    public void ReserveStock_WhenEnoughStock_UpdatesAvailability()
    {
        // Arrange
        var inventory = new Inventory(Guid.NewGuid(), 10);

        // Act
        inventory.ReserveStock(7);

        // Assert
        Assert.Equal(10, inventory.Quantity);
        Assert.Equal(7, inventory.ReservedQuantity);
        Assert.Equal(3, inventory.AvailableQuantity);
    }
    
    [Fact]
    public void ReserveStock_WhenInsufficientStock_Throws()
    {
        // Arrange
        var inventory = new Inventory(Guid.NewGuid(), 10);

        inventory.ReserveStock(7);

        // Act
        var action = () => inventory.ReserveStock(5);

        // Assert
        Assert.Throws<InvalidOperationException>(action);

        Assert.Equal(7, inventory.ReservedQuantity);
        Assert.Equal(3, inventory.AvailableQuantity);
    }
    
    
}