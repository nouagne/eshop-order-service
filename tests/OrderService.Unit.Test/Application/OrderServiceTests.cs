using FluentValidation;
using FluentValidation.Results;
using Moq;
using OrderService.Application.Contracts.Repositories;
using OrderService.Domain.Entities;

namespace OrderService.Unit.Test.Application;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _orderRepository = new();
    private readonly Mock<IValidator<Order>> _validator = new();
    private readonly OrderService.Application.Services.OrderService _service;

    public OrderServiceTests()
    {
        _service = new OrderService.Application.Services.OrderService(_orderRepository.Object, _validator.Object);
    }
    
    [Fact]
    public async Task WhenValidationFails_ShouldReturnFailure()
    {
        var order = new Order { OrderDate = DateTime.Now, CustomerId = Guid.NewGuid() };
        
        var failures = new List<ValidationFailure> {
            new("test", "failure")
        };
        
        _validator.Setup(v => v.ValidateAsync(order, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(failures));
        
        var result = await _service.AddAsync(order);
        
        Assert.NotNull(result);
        Assert.True(result.IsFailure);
        _orderRepository.Verify(r => r.AddAsync(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task WhenValidationSucceeds_ShouldReturnSuccess()
    {
        var order = new Order { OrderDate = DateTime.Now, CustomerId = Guid.NewGuid() };

        _validator.Setup(v => v.ValidateAsync(order, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        
        var result = await _service.AddAsync(order);
        
        Assert.NotNull(result);
        Assert.True(result.IsSuccess);
        _orderRepository.Verify(r => r.AddAsync(It.IsAny<Order>()), Times.Once);
    }
}