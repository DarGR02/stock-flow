namespace StockFlow.Domain;

public sealed record Money
{
    public decimal Amount { get; }
    public string Currency { get; }
    
    public Money(decimal amount, string currency)
    {
        ValidatePositiveAmount(amount);
        ValidateCurrency(currency);
        
        Amount = amount;
        Currency = currency;
    }

    public Money Add(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);
        ValidateIsSameCurrency(other.Currency);
        
        return new Money(checked(Amount + other.Amount), Currency);
    }

    public Money Subtract(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);
        ValidateIsSameCurrency(other.Currency);
        ValidateValidAmount(other.Amount);
            

        return new Money(checked(Amount - other.Amount), Currency);
    }

    private static void ValidatePositiveAmount(decimal amount)
    {
        if (amount < 0) 
            throw new ArgumentOutOfRangeException(nameof(amount), "El importe no puede ser negativo.");
    }

    private static void ValidateCurrency(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("La moneda es obligatoria.", nameof(currency));
    }
    
    private void ValidateIsSameCurrency(string currency)
    {
        if (Currency != currency)
            throw new InvalidOperationException("Las monedas deben coincidir.");
    }

    private void ValidateValidAmount(decimal amount)
    {
        if (Amount < amount)
            throw new ArgumentException("No podemos restar una cantidad mayor que el importe original.");
    }
}