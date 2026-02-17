using Microsoft.AspNetCore.Authentication.JwtBearer;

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
            services.AddScoped<ITokenServices , TokenServices>();
            services.AddScoped<ISendEmailService, SendEmailService>();


            //Token Settings
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddCookie()
                        .AddJwtBearer(opt =>
                        {
                            opt.TokenValidationParameters = new TokenValidationParameters
                            {
                                ValidateIssuer = true,
                                ValidateAudience = true,
                                ValidateLifetime = true,
                                ValidateIssuerSigningKey = true,
                                ValidIssuer = configuration["JWT:Issuer"],
                                ValidAudience = configuration["JWT:Audience"],
                                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Key"]!))
                            };

                            opt.Events = new JwtBearerEvents
                            {
                                OnMessageReceived = context =>
                                {
                                    var token = context.Request.Cookies["ACCESS_TOKEN"];
                                    if (!string.IsNullOrEmpty(token))
                                    {
                                        context.Token = token;
                                    }
                                    return Task.CompletedTask;
                                }
                            };
                        });

            return services;
        }
    }
}
