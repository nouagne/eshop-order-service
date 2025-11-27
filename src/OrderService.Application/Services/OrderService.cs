using FluentValidation;
using OrderService.Application.Contracts.Repositories;
using OrderService.Application.Contracts.Services;
using OrderService.Domain;
using OrderService.Domain.Entities;

namespace OrderService.Application.Services;

public class OrderService(IOrderRepository orderRepository, IValidator<Order> validator) : IOrderService
{
    public async Task<Result<Guid>> AddAsync(Order order)
    {
        var result = await validator.ValidateAsync(order);
        if (!result.IsValid)
            return Result.Failure<Guid>(Error.Validation("Validation errors", result.Errors));
        
        await orderRepository.AddAsync(order);

        return Result.Success(order.Id );
    }

    public async Task<Result<Order>> GetById(Guid orderId)
    {
        var order = await orderRepository.GetById(orderId);
        if(order == null)
            return Result.Failure<Order>(Error.NotFound("Order not found", orderId));
        
        return Result.Success(order);
    }
}