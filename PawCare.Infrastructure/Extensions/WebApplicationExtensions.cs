
namespace PawCare.Infrastructure.Extensions
{
    using Microsoft.AspNetCore.Builder;
    using Microsoft.Extensions.DependencyInjection;

    using PawCareApp.Data.Seeding.Utilities;


    public static class WebApplicationExtensions
    {
        public static WebApplication AddDefaultRoles(this WebApplication app) 
        {
            using IServiceScope serviceScope = app.Services.CreateScope();
            IServiceProvider serviceProvider = serviceScope.ServiceProvider;

            IdentitySeeder.SeedRoles(serviceProvider);

            return app;
        }
    }
}
