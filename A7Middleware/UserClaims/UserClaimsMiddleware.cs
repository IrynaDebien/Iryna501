using Iryna501.A1Data.B2Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Text.Json;

namespace Iryna501.A7Middleware.UserClaims
{
    public class UserClaimsMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<UserClaimsMiddleware> _logger;

        public UserClaimsMiddleware(RequestDelegate next, ILogger<UserClaimsMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await context.Session.LoadAsync(); // 👈 Обязательно

            var session = context.Session.GetString("UserAccess");

            if (!string.IsNullOrEmpty(session))
            {
                try
                {
                    var access = JsonSerializer.Deserialize<E3UserAccess>(session);

                    if (access?.User != null)
                    {
                        var user = access.User;

                        // 🛠 Восстанавливаем Id, если он пустой
                        if (user.Id == Guid.Empty && access.UserId != Guid.Empty)
                        {
                            user.Id = access.UserId;
                            _logger.LogWarning("🛠 Восстановлен user.Id из access.UserId: {Id}", user.Id);
                        }

                        // 🚫 Прерываем восстановление, если пользователь удалён
                        if (user.DeletedAt.HasValue)
                        {
                            _logger.LogWarning("🚫 Пользователь удалён: {Email} | DeletedAt: {DeletedAt}", user.Email, user.DeletedAt);

                            context.Session.Remove("UserAccess");
                            await context.SignOutAsync();

                            context.Items["DeletedReason"] = "Ваш аккаунт удалён. Обратитесь к администратору сайта за помощью, если хотите его восстановить.";
                            context.Response.Redirect("/Account/Login");
                            return;
                        }

                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                            new Claim(ClaimTypes.Name, user.Name ?? string.Empty),
                            new Claim(ClaimTypes.Email, user.Email ?? access.Login ?? string.Empty),
                            new Claim(ClaimTypes.Role, access.RoleId ?? "Guest"),
                            new Claim("RoleDescription", access.Role?.Description ?? "")
                        };

                        if (user.Birthdate.HasValue)
                        {
                            claims.Add(new Claim(
                                ClaimTypes.DateOfBirth,
                                user.Birthdate.Value.ToString("yyyy-MM-dd")
                            ));
                        }

                        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var principal = new ClaimsPrincipal(identity);

                        context.User = principal;

                        _logger.LogInformation("✅ ClaimsPrincipal восстановлен: {Name} | {Email} | {Role}",
                            user.Name, user.Email ?? access.Login, access.Role?.Description ?? access.RoleId);

                        _logger.LogInformation("🧪 ClaimTypes.NameIdentifier добавлен: {Id}", user.Id);
                    }
                    else
                    {
                        _logger.LogWarning("⚠️ Объект E3UserAccess десериализован, но User == null");
                    }
                }
                catch (JsonException ex)
                {
                    _logger.LogWarning(ex, "❌ Ошибка десериализации объекта E3UserAccess из сессии");
                }
            }
            else
            {
                _logger.LogDebug("ℹ️ Сессия 'UserAccess' отсутствует или пуста");
            }

            await _next(context);
        }
    }
}
