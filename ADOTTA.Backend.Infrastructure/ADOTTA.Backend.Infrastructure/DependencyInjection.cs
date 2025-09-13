using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Infrastructure.Data;
using ADOTTA.Backend.Infrastructure.Repositories;
using ADOTTA.Backend.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ADOTTA.Backend.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        services.AddDbContext<ADOTTADbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ADOTTADbContext).Assembly.FullName)));

        // Repository Pattern
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // SAP B1 Services
        services.AddHttpClient<ISAPB1ServiceLayerService, SAPB1ServiceLayerService>();
        services.AddScoped<ISAPB1ODBCService, SAPB1ODBCService>();
        services.AddScoped<ISAPB1HybridService, SAPB1HybridService>();

        return services;
    }
}
