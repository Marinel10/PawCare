

namespace PawCare.Infrastructure.Middlewares
{
    using Microsoft.AspNetCore.Http;
    using System.Runtime.CompilerServices;
    using static PawCare.GCommon.Constants.ApplicationConstatns;
    public class AdminRedirectMiddleware
    {
        private readonly RequestDelegate next;
        private readonly string redirectPath;

        public AdminRedirectMiddleware(RequestDelegate next, string redirectPath)
        {
            this.next = next;
            this.redirectPath = redirectPath;
        }

        public async Task InvokeAsync(HttpContext context)
        {

            if (context.Request.Path == ApplicationHomePagePath)
            {
                bool isAuthenticated = context.User?.Identity?.IsAuthenticated ?? false;
                bool isAdmin = context.User!.IsInRole(AdminRoleName);


                if (isAuthenticated && isAdmin)
                {
                    context.Response.Redirect(this.redirectPath);
                    return;
                }
            }

            await next(context);
        }
    }
}
