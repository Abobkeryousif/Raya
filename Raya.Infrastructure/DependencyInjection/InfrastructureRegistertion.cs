using Microsoft.Extensions.Configuration;

namespace Raya.Infrastructure.DependencyInjection
{
    public static class InfrastructureRegistertion
    {
        public static IServiceCollection InfrastructureReigster (this IServiceCollection services,IConfiguration configuration)
        {

            services.AddDbContext<ApplicationDbContaxt>(option =>
            {
                option.UseSqlServer(configuration.GetConnectionString("Default"));  
            });

            return services;
        }
    }
}
