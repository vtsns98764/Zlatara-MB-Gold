using FluentValidation;
using MBGold.Application.Common.Behaviors;
using MBGold.Application.Features.Cart.Commands.AddToCart;
using MBGold.Application.Features.Cart.Commands.UpdateCartItem;
using Microsoft.Extensions.DependencyInjection;
using MediatR;

namespace MBGold.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        services.AddScoped<IValidator<AddToCartCommand>, AddToCartCommandValidator>();
        services.AddScoped<IValidator<UpdateCartItemCommand>, UpdateCartItemCommandValidator>();

        return services;
    }
}