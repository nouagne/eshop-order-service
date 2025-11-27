using OrderService.Domain;
using OrderService.Domain.Entities;

namespace OrderService.Application.Contracts.Repositories;

public interface IOrderRepository
{
    Task AddAsync(Order order);
    
    Task<Order?> GetById(Guid orderId);
}