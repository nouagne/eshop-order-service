using OrderService.Domain.Entities;

namespace OrderService.API.Features.Orders.Models.Create;

public sealed class CreateOrderRequest
{
    public Guid CustomerId { get; set; }
    public required List<CreateOrderLineRequest> OrderLines { get; init; }
}