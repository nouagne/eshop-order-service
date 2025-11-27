using Microsoft.AspNetCore.Mvc;
using OrderService.API.Extensions;
using OrderService.API.Features.Orders.Models.Create;
using OrderService.Application.Contracts.Services;
using OrderService.Domain.Entities;

namespace OrderService.API.Features.Orders;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(ILogger<OrdersController> logger, IOrderService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(201)]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var order = new Order
        {
            CustomerId = request.CustomerId,
            OrderStatus = OrderStatus.Pending,
        };

        foreach (var orderLine in request.OrderLines)
            order.AddOrderLine(orderLine.ProductId, orderLine.UnitPrice, orderLine.Quantity);

        var result = await service.AddAsync(order);

        return result.ToActionResult("GetById", new { orderId = result.Value });
    }
    
    
    [HttpGet("{orderId:guid}", Name = "GetById")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(Guid orderId)
    {
        var result = await service.GetById(orderId);
        return result.ToActionResult();
    }
}