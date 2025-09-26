using PROJ01.OrderSystem.Models;
using PROJ01.OrderSystem.Repositories.Abstraction;
using PROJ01.OrderSystem.Repositories.Implementation;
using PROJ01.ProductSystem.Repositories.Implementation;

namespace PROJ01.OrderSystem.Extensions;

public static class RepositoryExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IRepository<Product>, ProductRepository>();

        return services;
    }
}
