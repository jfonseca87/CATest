using Microsoft.Extensions.DependencyInjection;

namespace CA.Test.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddAplicationServices(this IServiceCollection services)
    {
        services.AddMediatR(conf => 
        {
            conf.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
        });
        
        return services;
    }
}