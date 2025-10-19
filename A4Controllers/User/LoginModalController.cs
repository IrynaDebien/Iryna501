using Iryna501.A1Data.B5Services.S1Interfaces;
using Iryna501.A5Services.Kdf;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;


namespace Iryna501.A4Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginModalController : ControllerBase   /*предназначенный для входа в систему через модальное окно или внешний JavaScript-клиент*/
    {
        private readonly I3UserAccessService _accessService;
        private readonly IKdfService _kdfService;

        public LoginModalController(I3UserAccessService accessService, IKdfService kdfService)
        {
            _accessService = accessService;
            _kdfService = kdfService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
                return Unauthorized(new { error = "Отсутствует заголовок авторизации" });

            var authHeader = Request.Headers["Authorization"].ToString();
            if (!authHeader.StartsWith("Basic "))
                return Unauthorized(new { error = "Неверная схема авторизации" });

            var encoded = authHeader.Substring("Basic ".Length).Trim();
            string decoded;
            try
            {
                decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
            }
            catch
            {
                return Unauthorized(new { error = "Некорректный формат Base64" });
            }

            if (!decoded.Contains(":"))
                return Unauthorized(new { error = "Неверный формат логина и пароля" });

            var parts = decoded.Split(':');
            if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(parts[1]))
                return Unauthorized(new { error = "Пустой логин или пароль" });

            var access = await _accessService.GetByLoginAsync(parts[0]);
            var isValid = access != null && _kdfService.Dk(parts[1], access.Salt) == access.Dk;

            if (!isValid || access.User == null)
                return Unauthorized(new { error = "Неверный email или пароль" });

            var sessionData = JsonSerializer.Serialize(access);
            HttpContext.Session.SetString("UserAccess", sessionData);



            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, access.User.Name),
                new Claim(ClaimTypes.Email, access.Login),
                new Claim(ClaimTypes.Role, access.RoleId)
            };

            if (access.User.Birthdate.HasValue)
            {
                claims.Add(new Claim(
                    ClaimTypes.DateOfBirth,
                    access.User.Birthdate.Value.ToString("yyyy-MM-dd")
                ));
            }


            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);




            return Ok(new
            {
                name = access.User.Name,
                role = access.RoleId,
                birthdate = access.User.Birthdate?.ToString("yyyy-MM-dd")
            });
        }
    }
}
