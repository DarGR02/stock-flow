namespace StockFlow.Domain;

public class Order
{
    private readonly List<OrderLine> _lines = new();

    public Guid Id { get; } = Guid.NewGuid();
    
    public OrderStatus Status { get; private set; } = OrderStatus.Draft;

    public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();


    public void AddLine(Guid productId, Money unitPrice, int quantity)
    {
        EnsureDraft();
        
        var newLine = new OrderLine(productId, unitPrice, quantity);
        
        if (_lines.Count > 0 && _lines[0].UnitPrice.Currency != unitPrice.Currency)
        {
            throw new InvalidOperationException("Todas las líneas deben tener la misma moneda.");
        }
        
        var index = _lines.FindIndex(line => line.ProductId == productId);
        if (index == -1)
        {
            _lines.Add(newLine);
            return;
        }

        var existingLine = _lines[index];
        if (existingLine.UnitPrice != newLine.UnitPrice)
        {
            throw new InvalidOperationException("El producto ya existe con un precio diferente.");
        }
        
        var newQuantity = checked(existingLine.Quantity + newLine.Quantity);
        var updatedLine = new OrderLine(productId, existingLine.UnitPrice, newQuantity);
        
        _lines[index] = updatedLine;
    }
    
    public void Confirm()
    {
        EnsureDraft();

        if (_lines.Count == 0)
            throw new InvalidOperationException("No se puede confirmar un pedido vacío.");
        
        _ = GetTotal();

        Status = OrderStatus.Confirmed;
    }

    public void Cancel()
    {
        EnsureDraft();

        Status = OrderStatus.Cancelled;
    }
    
    public void MarkShipped()
    {
        if (Status != OrderStatus.Confirmed)
            throw new InvalidOperationException(
                "Solo se pueden enviar pedidos confirmados.");

        Status = OrderStatus.Shipped;
    }

    
    public Money GetTotal()
    {
        if (_lines.Count == 0)
            throw new InvalidOperationException(
                "No se puede calcular el total de un pedido vacío.");

        var currency = _lines[0].UnitPrice.Currency;
        var total = new Money(0m, currency);

        foreach (var line in _lines)
        {
            total = total.Add(line.Subtotal);
        }

        return total;
    }
    
    private void EnsureDraft()
    {
        if (Status != OrderStatus.Draft)
            throw new InvalidOperationException("La operación solo está permitida " + "en pedidos en estado Draft.");
    }
}