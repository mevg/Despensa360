using Despensa360.Infrastructure.Persistence;
using Despensa360.Infrastructure.Persistence.Repositories;

using Microsoft.Extensions.Configuration;

namespace Despensa360.Infrastructure;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                b =>
                    b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        return services;
    }
}