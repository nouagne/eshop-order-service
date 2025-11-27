using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Contracts.Services;
using OrderService.Application.Validators;
using OrderService.Domain.Entities;

namespace OrderService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddTransient<IOrderService, Services.OrderService>();
        services.AddTransient<IValidator<Order>, OrderValidator>();
        services.AddTransient<IValidator<OrderLine>, OrderLineValidator>();
        return services;
    }
    
}