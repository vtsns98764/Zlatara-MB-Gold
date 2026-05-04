using System;
using MBGold.Infrastructure.Persistence;
using MBGold.Infrastructure.Persistence.Repositories;
using MBGold.Infrastructure.Services;
using MBGold.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MBGold.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<MBGoldDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddHttpClient<ReplicateApiClient>(client =>
        {
            client.BaseAddress = new Uri("https://api.replicate.com/v1");
            client.Timeout = TimeSpan.FromSeconds(45);
        });

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<IAiGenerationRepository, AiGenerationRepository>();
        services.AddScoped<IImageStorageService, CloudinaryImageStorageService>();
        services.AddScoped<IAiService, AiService>();

        return services;
    }
}