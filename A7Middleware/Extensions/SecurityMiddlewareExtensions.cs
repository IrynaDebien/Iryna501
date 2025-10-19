using Microsoft.AspNetCore.Builder;

namespace Iryna501.A7Middleware.Extensions
{
    public static class SecurityMiddlewareExtensions
    {
        public static IApplicationBuilder UseSecurityLogging(this IApplicationBuilder app)
        {
            return app.UseMiddleware<SecurityMiddleware>();
        }
    }
}


