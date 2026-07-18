using Golabgiri.Application.Repositories;
using Golabgiri.Infrastracture.Context;
using Golabgiri.Infrastracture.Persistence.SqlServer.Ef_Core.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Golabgiri.Infrastracture;

public static class DependencyInjection
{
    public static void RegisterInfrastracture(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Default")));
        
        services.AddScoped<IUserRepository,UserRepository>();
        services.AddScoped<IUnitRepository,UnitRepository>();
        services.AddScoped<ICustomerRepository,CustomerRepository>();
        services.AddScoped<IProductRepository,ProductRepository>();
    }
}