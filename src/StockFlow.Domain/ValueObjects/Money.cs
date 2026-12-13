namespace StockFlow.Domain;

public sealed record Money
{
    private static readonly HashSet<string> SupportedCurrencies = new(StringComparer.Ordinal)
    {
        "USD",
        "EUR",
        "CAD",
        "DOP",
        "GBP",
        "JPY",
        "CUP",
    };
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        ValidateNonNegativeAmount(amount);

        Amount = amount;
        Currency = ValidateAndNormalizeCurrency(currency);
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
        ValidateSufficientAmount(other.Amount);

        return new Money(checked(Amount - other.Amount), Currency);
    }

    private static void ValidateNonNegativeAmount(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                "El importe no puede ser negativo."
            );
    }

    private static string ValidateAndNormalizeCurrency(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("La moneda es obligatoria.", nameof(currency));

        string normalizedCurrency = currency.Trim().ToUpperInvariant();
        if (!SupportedCurrencies.Contains(normalizedCurrency))
            throw new ArgumentException(
                $"La moneda '{normalizedCurrency}' no está soportada.",
                nameof(currency)
            );

        return normalizedCurrency;
    }

    private void ValidateIsSameCurrency(string currency)
    {
        if (Currency != currency)
            throw new InvalidOperationException("Las monedas deben coincidir.");
    }

    private void ValidateSufficientAmount(decimal amount)
    {
        if (Amount < amount)
            throw new ArgumentException(
                "No podemos restar una cantidad mayor que el importe original."
            );
    }
}

