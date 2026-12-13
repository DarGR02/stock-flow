namespace StockFlow.Domain;

public sealed record Quantity
{
    public int value { get; }
    public static Quantity Zero { get; } = new Quantity(0);

    public Quantity(int quantity)
    {
        ValidateNonNegativeQuantity(quantity);

        value = quantity;
    }

    public Quantity Add(Quantity other)
    {
        ArgumentNullException.ThrowIfNull(other);

        return new Quantity(checked(value + other.value));
    }

    public Quantity Subtract(Quantity other)
    {
        ArgumentNullException.ThrowIfNull(other);
        ValidateSufficientQty(other.value);

        return new Quantity(value - other.value);
    }

    private static void ValidateNonNegativeQuantity(int quantity)
    {
        if (quantity < 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "La cantidad no puede ser negativo."
            );
    }

    private void ValidateSufficientQty(int quantity)
    {
        if (value < quantity)
        {
            throw new InvalidOperationException(
                "No podemos restar una cantidad mayor que el importe original."
            );
        }
    }
}
