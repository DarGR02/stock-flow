using StockFlow.Domain;
namespace StockFlow.Domain.Tests;

public class MoneyTests
{
    [Fact]
    public void TwoMoneyObjects_WithSameValues_AreEqual()
    {
        var first = new Money(80m, "USD");
        var second = new Money(80m, "USD");

        Assert.Equal(first, second);
        Assert.True(first == second);
    }

    [Fact]
    public void CreateMoney_WithNegativeAmount_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Money(-10m, "USD"));
    }
    
    [Fact]
    public void Add_WithSameCurrency_ReturnsNewMoney()
    {
        // Arrange
        var money1 = new Money(80m, "USD");
        var money2 = new Money(20m, "USD");

        // Act
        var result = money1.Add(money2);

        // Assert
        Assert.Equal(100m, result.Amount);
        Assert.Equal("USD", result.Currency);

        // Verificar inmutabilidad
        Assert.Equal(80m, money1.Amount);
        Assert.Equal(20m, money2.Amount);

        // Verificar que es una nueva instancia
        Assert.NotSame(money1, result);
    }
}