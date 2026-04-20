using Microsoft.Extensions.DependencyInjection;
using TaxiBookingSystem.Application.Interfaces;

namespace TaxiBookingSystem.Infrastructure.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IRideService, RideService>();
        return services;
    }
}
