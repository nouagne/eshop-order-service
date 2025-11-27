namespace OrderService.API.Features.Orders.Models.Create;

public class CreateOrderLineRequest
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}