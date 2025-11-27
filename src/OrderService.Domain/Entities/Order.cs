namespace OrderService.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid CustomerId { get; init; }
    public DateTime OrderDate { get; init; } = DateTime.UtcNow;
    public OrderStatus OrderStatus { get; init; }

    public decimal TotalPrice => _orderLines.Aggregate(0m, (acc, l) => acc + l.UnitPrice * l.Quantity);
    
    private readonly List<OrderLine> _orderLines = new();
    public IReadOnlyList<OrderLine> Lines => _orderLines;

    public Result AddOrderLine(Guid productId, decimal unitPrice, int quantity)
    {
        if (quantity <= 0) return Result.Failure(Error.InvalidQantity);
        if (unitPrice <= 0) return Result.Failure(Error.InvalidUnitPrice);
        
        _orderLines.Add(new OrderLine(productId, unitPrice, quantity));
        return Result.Success();
    }
}