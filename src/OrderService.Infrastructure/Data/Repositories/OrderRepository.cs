using Microsoft.EntityFrameworkCore;
using OrderService.Application.Contracts.Repositories;
using OrderService.Domain.Entities;

namespace OrderService.Infrastructure.Data.Repositories;

public class OrderRepository(AppDbContext context) : IOrderRepository
{
    public async Task AddAsync(Order order)
    {
        context.Add(order);
        await context.SaveChangesAsync();
    }

    public async Task<Order?> GetById(Guid orderId)
    {
        return await context.Orders
            .AsNoTracking()
            .Include(o => o.Lines)
            .FirstOrDefaultAsync(o => o.Id == orderId);

    }
}