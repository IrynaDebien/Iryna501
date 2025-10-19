using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B5Services.S1Interfaces;
using Iryna501.A2Models.M3Account;
using Iryna501.A5Services.Kdf;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace Iryna501.A4Controllers.User
{
    public class AccountController : Controller
    {
        private readonly I1UserService _userService;
        private readonly I3UserAccessService _accessService;
        private readonly IKdfService _kdfService;
        private readonly I4TimestampService _timestampService;

        public AccountController(
            I1UserService userService,
            I3UserAccessService accessService,
            IKdfService kdfService,
            I4TimestampService timestampService)
        {
            _userService = userService;
            _accessService = accessService;
            _kdfService = kdfService;
            _timestampService = timestampService;
        }

        [HttpGet]
        public IActionResult SignUp() => View("/A3Views/Account/SignUp.cshtml");

        [HttpPost]
        public async Task<IActionResult> Register(SignUpFormModel model)
        {
            if (!ModelState.IsValid)
                return View("/A3Views/Account/SignUp.cshtml", model);

            var existingAccess = await _accessService.GetByLoginAsync(model.Email);
            if (existingAccess != null)
            {
                ModelState.AddModelError("Email", "Этот email уже используется");
                return View("/A3Views/Account/SignUp.cshtml", model);
            }

            var user = new E1User
            {
                Id = Guid.NewGuid(),
                Name = model.Name,
                Email = model.Email,
                Birthdate = model.Birthdate,
                RegisteredAt = DateTime.UtcNow
            };
            await _userService.AddAsync(user);

            var salt = Guid.NewGuid().ToString();
            var dk = _kdfService.Dk(model.Password, salt);

            var access = new E3UserAccess
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                RoleId = "Guest",
                Login = model.Email,
                Salt = salt,
                Dk = dk
            };
            await _accessService.AddAsync(access);

            return RedirectToAction("Success");
        }

        [HttpGet]
        public IActionResult Success() => View("/A3Views/Account/Success.cshtml");

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Items.ContainsKey("DeletedReason"))
            {
                TempData["Error"] = HttpContext.Items["DeletedReason"];
            }

            return View("/A3Views/Account/Login.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginFormModel model)
        {
            if (!ModelState.IsValid)
                return View("/A3Views/Account/Login.cshtml", model);

            var access = await _accessService.GetByLoginAsync(model.Email);
            var isValidPassword = access != null &&
                                  _kdfService.Dk(model.Password, access.Salt) == access.Dk;

            if (!isValidPassword || access.User == null)
            {
                ModelState.AddModelError(string.Empty, "Неверный email или пароль");
                return View("/A3Views/Account/Login.cshtml", model);
            }

            var user = await _userService.GetByIdAsync(access.UserId);
            if (user.DeletedAt.HasValue)
            {
                TempData["Error"] = "Ваш аккаунт удалён. Обратитесь к администратору сайта за помощью, если хотите его восстановить.";
                return RedirectToAction("Login");
            }

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var agent = Request.Headers["User-Agent"].ToString() ?? "unknown";
            _timestampService.SaveLogin(access.UserId, ip, agent);

            var fullAccess = new E3UserAccess
            {
                Id = access.Id,
                UserId = access.UserId,
                RoleId = access.RoleId,
                Login = access.Login,
                Salt = access.Salt,
                Dk = access.Dk,
                Role = access.Role,
                User = new E1User
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Birthdate = user.Birthdate,
                    RegisteredAt = user.RegisteredAt,
                    DeletedAt = user.DeletedAt
                }
            };

            var sessionData = JsonSerializer.Serialize(fullAccess);
            HttpContext.Session.SetString("UserAccess", sessionData);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Name ?? string.Empty),
                new Claim(ClaimTypes.Email, access.Login ?? string.Empty),
                new Claim(ClaimTypes.Role, access.RoleId),
                new Claim("RoleDescription", access.Role?.Description ?? "")
            };

            if (user.Birthdate.HasValue)
            {
                claims.Add(new Claim(ClaimTypes.DateOfBirth, user.Birthdate.Value.ToString("yyyy-MM-dd")));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Success");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Remove("UserAccess");
            return RedirectToAction("Index", "Home");
        }
    }
}
