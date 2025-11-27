namespace OrderService.Domain.Entities;

public class OrderLine
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    internal OrderLine(Guid productId, decimal unitPrice, int quantity)
    {
        ProductId = productId; Quantity = quantity; UnitPrice = unitPrice;
    }
}