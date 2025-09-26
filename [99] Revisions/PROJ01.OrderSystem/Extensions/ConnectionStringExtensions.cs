using Microsoft.EntityFrameworkCore;
using PROJ01.OrderSystem.Data;

namespace PROJ01.OrderSystem.Extensions;

public static class ConnectionStringExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, string sqlConnection)
    {
        services.AddDbContext<AppDbContext>(_options =>
        {
            _options.UseSqlServer(sqlConnection);
        });
        return services;
    }
}