
namespace PawCare.Infrastructure.Extensions
{
    using Microsoft.AspNetCore.Builder;

    using PawCare.Infrastructure.Middlewares;
    public static class AdminRedirectionMiddlewareExtensions
    {
        public static IApplicationBuilder UseAdminHomePageRedirect(this IApplicationBuilder app, string adminHomePage)
        {

            app.UseMiddleware<AdminRedirectMiddleware>(adminHomePage);


            return app;


        }


    }
}
