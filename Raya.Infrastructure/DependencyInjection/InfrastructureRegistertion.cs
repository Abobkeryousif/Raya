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

            services.AddScoped<IUnitofwork , Unitofwork>();

            return services;
        }
    }
}
