namespace StockFlow.Domain;

public sealed record Quantity
{
    public int Value { get; }
    public static Quantity Zero { get; } = new Quantity(0);

    public Quantity(int quantity)
    {
        ValidateNonNegativeQuantity(quantity);

        Value = quantity;
    }

    public Quantity Add(Quantity other)
    {
        ArgumentNullException.ThrowIfNull(other);

        return new Quantity(checked(Value + other.Value));
    }

    public Quantity Subtract(Quantity other)
    {
        ArgumentNullException.ThrowIfNull(other);
        ValidateSufficientQty(other.Value);

        return new Quantity(Value - other.Value);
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
        if (Value < quantity)
        {
            throw new InvalidOperationException(
                "No podemos restar una cantidad mayor que el importe original."
            );
        }
    }
}
