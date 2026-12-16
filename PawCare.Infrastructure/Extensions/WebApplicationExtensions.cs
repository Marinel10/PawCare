
namespace PawCare.Infrastructure.Extensions
{
    using Microsoft.AspNetCore.Builder;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Configuration;

    using PawCareApp.Data.Seeding.Utilities;


    public static class WebApplicationExtensions
    {
        public static WebApplication AddDefaultRoles(this WebApplication app, IConfiguration configuration) 
        {
            using IServiceScope serviceScope = app.Services.CreateScope();
            IServiceProvider serviceProvider = serviceScope.ServiceProvider;


            string adminEmail = configuration.GetValue<string>("UserSeed:AdminAccount:Email")
                ?? throw new ArgumentException();
            string adminPassword = configuration.GetValue<string>("UserSeed:AdminAccount:Password")
                ?? throw new ArgumentException();

            IdentitySeeder.SeedRoles(serviceProvider);
            IdentitySeeder.SeedAdminUser(serviceProvider, adminEmail, adminPassword);

            return app;
        }



    }
}
