





using E.Infrastructure.Identity;
using E.Infrastructure.Identity.Configurations;
using E.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace E.Infrastructure.DependencyInjection
{
    public static class IdentityServiceCollectionExtensions
    {

        public static IServiceCollection AddIdentityServices(this IServiceCollection services)
        {

             
            services.AddAuthentication();

            services
                .AddIdentityCore<ApplicationUser>()
                .AddRoles<IdentityRole<int>>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders();



            services.ConfigureOptions<IdentityPasswordConfiguration>();
            services.ConfigureOptions<IdentityUserConfiguration>();
            services.ConfigureOptions<IdentityLockoutConfiguration>();
            services.ConfigureOptions<IdentitySignInConfiguration>();
            

            return services;
        }
    }
}
