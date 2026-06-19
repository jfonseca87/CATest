
using CA.Test.Domain.Projects;
using CA.Test.Infrastructure.Projects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CA.Test.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        string connString = configuration.GetConnectionString("TimesheetDbConn") ??
            throw new KeyNotFoundException("Db Connection string not found.");

        services.AddDbContext<TimesheetDbContext>(opt => 
            opt.UseSqlServer(connString)
        );

        services.AddTransient<IProjectRepository, ProjectRepository>();

        return services;
    }
}