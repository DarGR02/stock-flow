namespace StockFlow.Domain.Tests;

public class OrderTest
{
    [Fact]
    public void AddLine_WhenProductAlreadyExists_MergesQuantities()
    {
        // Arrange
        var order = new Order();
        var productId = Guid.NewGuid();
        var price = new Money(80m, "USD");

        order.AddLine(productId, price, 2);

        var originalLine = order.Lines[0];

        // Act
        order.AddLine(productId, price, 3);

        // Assert
        var updatedLine = Assert.Single(order.Lines);

        Assert.Equal(5, updatedLine.Quantity);
        Assert.Equal(400m, order.GetTotal().Amount);

        // La instancia original no fue modificada.
        Assert.Equal(2, originalLine.Quantity);
        Assert.NotSame(originalLine, updatedLine);
    }
    
    [Fact]
    public void AddLine_WhenSameProductHasDifferentPrice_Throws()
    {
        // Arrange
        var order = new Order();
        var productId = Guid.NewGuid();

        order.AddLine(
            productId,
            new Money(80m, "USD"),
            2
        );

        // Act
        var action = () => order.AddLine(
            productId,
            new Money(100m, "USD"),
            3
        );

        // Assert
        Assert.Throws<InvalidOperationException>(action);

        var line = Assert.Single(order.Lines);

        Assert.Equal(2, line.Quantity);
        Assert.Equal(80m, line.UnitPrice.Amount);
    }
    
    [Fact]
    public void Confirm_WithLines_ChangesStatusToConfirmed()
    {
        // Arrange
        var order = new Order();

        order.AddLine(
            Guid.NewGuid(),
            new Money(80m, "USD"),
            2
        );

        // Act
        order.Confirm();

        // Assert
        Assert.Equal(
            OrderStatus.Confirmed,
            order.Status
        );
    }
    
    [Fact]
    public void Confirm_WhenOrderIsEmpty_ThrowsException()
    {
        // Arrange
        var order = new Order();

        // Act
        var action = () => order.Confirm();

        // Assert
        Assert.Throws<InvalidOperationException>(action);

        Assert.Equal(
            OrderStatus.Draft,
            order.Status
        );
    }
    
    [Fact]
    public void AddLine_WhenOrderIsConfirmed_ThrowsException()
    {
        // Arrange
        var order = new Order();

        order.AddLine(
            Guid.NewGuid(),
            new Money(80m, "USD"),
            1
        );

        order.Confirm();

        // Act
        var action = () => order.AddLine(
            Guid.NewGuid(),
            new Money(50m, "USD"),
            2
        );

        // Assert
        Assert.Throws<InvalidOperationException>(action);

        Assert.Single(order.Lines);

        Assert.Equal(
            OrderStatus.Confirmed,
            order.Status
        );
    }
    
    
    [Fact]
    public void Confirm_WhenAlreadyConfirmed_ThrowsException()
    {
        // Arrange
        var order = new Order();

        order.AddLine(
            Guid.NewGuid(),
            new Money(80m, "USD"),
            2
        );

        order.Confirm();

        // Act
        var action = () => order.Confirm();

        // Assert
        Assert.Throws<InvalidOperationException>(action);

        Assert.Equal(
            OrderStatus.Confirmed,
            order.Status
        );

        Assert.Equal(160m, order.GetTotal().Amount);
    }

    
}