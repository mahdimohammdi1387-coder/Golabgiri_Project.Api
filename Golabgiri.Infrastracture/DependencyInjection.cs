using Golabgiri.Application.Repositories;
using Golabgiri.Infrastracture.Context;
using Golabgiri.Infrastracture.Persistence.Dapper;
using Golabgiri.Infrastracture.Persistence.EfCore.Repositories;
using Golabgiri.Infrastracture.Persistence.Mongo;
using Golabgiri.Infrastracture.Persistence.Mongo.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Golabgiri.Infrastracture;

public static class DependencyInjection
{
    public static void RegisterInfrastracture(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Postgre")));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitRepository, UnitRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();

        services.AddScoped<IDbConnectionFactory, SqlConnectionFactory>();
        services.AddMongo(configuration);
    }

    private static void AddMongo(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MongoSettings>(configuration.GetSection(MongoSettings.SectionName));

        MongoMappingConfig.Register();

        services.AddSingleton<MongoContext>();
        services.AddScoped<IExceptionLogRepository, ExceptionLogRepository>();
    }
}