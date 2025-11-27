namespace OrderService.Domain.Entities;

public enum OrderStatus
{
    Pending = 1,
    Delivered = 2,
    Shipped = 3,
    Paid = 4,
    Canceled = 5
}