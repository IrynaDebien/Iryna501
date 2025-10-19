using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B5Services.S1Interfaces;
using Iryna501.A7Middleware.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Iryna501.A7Middleware
{
    public class SecurityMiddleware : IMiddleware
    {
        private readonly I5RequestLogService _logService;
        private readonly SecurityLoggingOptions _options;

        public SecurityMiddleware(I5RequestLogService logService, IOptions<SecurityLoggingOptions> options)
        {
            _logService = logService;
            _options = options.Value;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var path = context.Request.Path.Value?.ToLower();

            // 🔹 Пропустить внутренние вызовы к /Home/Index
            if (string.IsNullOrEmpty(path) || path == "/home/index")
            {
                await next(context);
                return;
            }

            // 🔹 Пропустить статические файлы по расширению
            if (_options.SkipStaticFiles &&
                (path.EndsWith(".css") ||
                 path.EndsWith(".js") ||
                 path.EndsWith(".png") ||
                 path.EndsWith(".jpg") ||
                 path.EndsWith(".jpeg") ||
                 path.EndsWith(".gif") ||
                 path.EndsWith(".ico") ||
                 path.EndsWith(".svg") ||
                 path.EndsWith(".woff") ||
                 path.EndsWith(".woff2") ||
                 path.EndsWith(".ttf") ||
                 path.EndsWith(".eot")))
            {
                await next(context);
                return;
            }

            // 🔹 Пропустить анонимных пользователей, если требуется авторизация
            if (_options.RequireAuthentication &&
                (context.User?.Identity == null || !context.User.Identity.IsAuthenticated))
            {
                await next(context);
                return;
            }

            var sw = Stopwatch.StartNew();
            await next(context);
            sw.Stop();

            // 🔹 Логировать после завершения ответа
            context.Response.OnCompleted(async () =>
            {
                var log = new E5RequestLog
                {
                    Id = Guid.NewGuid(),
                    Timestamp = DateTime.UtcNow,
                    Url = context.Request.Path,
                    Method = context.Request.Method,
                    Username = !string.IsNullOrEmpty(context.User?.Identity?.Name)
                        ? context.User.Identity.Name
                        : "anonymous",
                    IpAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    StatusCode = context.Response.StatusCode,
                    DurationMs = (int)sw.ElapsedMilliseconds
                };

                await _logService.SaveAsync(log);
            });
        }
    }
}
