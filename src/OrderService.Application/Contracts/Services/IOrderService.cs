using OrderService.Domain;
using OrderService.Domain.Entities;

namespace OrderService.Application.Contracts.Services;

public interface IOrderService
{
    Task<Result<Guid>> AddAsync(Order order);
    
    Task<Result<Order>> GetById(Guid orderId);
} 