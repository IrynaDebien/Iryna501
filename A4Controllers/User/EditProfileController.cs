using Iryna501.A1Data.B2Entities;
using Iryna501.A1Data.B5Services.S1Interfaces;
using Iryna501.A2Models.M3Account;
using Iryna501.A5Services.Kdf;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Text.Json;

namespace Iryna501.A4Controllers.User
{
    public class EditProfileController : Controller
    {
        private readonly I1UserService _userService;
        private readonly I3UserAccessService _accessService;
        private readonly IKdfService _kdfService;
        private readonly ILogger<EditProfileController> _logger;

        public EditProfileController(
            I1UserService userService,
            I3UserAccessService accessService,
            IKdfService kdfService,
            ILogger<EditProfileController> logger)
        {
            _userService = userService;
            _accessService = accessService;
            _kdfService = kdfService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = new EditProfileModel
            {
                Name = User.FindFirst(ClaimTypes.Name)?.Value ?? "",
                Email = User.FindFirst(ClaimTypes.Email)?.Value ?? ""
            };

            return View("/A3Views/Account/EditProfile.cshtml", model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(EditProfileModel model)
        {
            if (!ModelState.IsValid)
                return View("/A3Views/Account/EditProfile.cshtml", model);

            var sessionData = HttpContext.Session.GetString("UserAccess");
            if (string.IsNullOrEmpty(sessionData))
                return RedirectToAction("Login", "Account");

            var access = JsonSerializer.Deserialize<E3UserAccess>(sessionData);
            if (access == null)
                return RedirectToAction("Login", "Account");

            var user = await _userService.GetByIdAsync(access.UserId);
            if (user == null)
                return RedirectToAction("Login", "Account");

            // 🔐 Смена пароля
            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                var currentDk = _kdfService.Dk(model.CurrentPassword ?? "", access.Salt);
                if (currentDk != access.Dk)
                {
                    TempData["Error"] = "Неверный текущий пароль";
                    return View("/A3Views/Account/EditProfile.cshtml", model);
                }

                var newSalt = Guid.NewGuid().ToString();
                var newDk = _kdfService.Dk(model.NewPassword, newSalt);

                access.Salt = newSalt;
                access.Dk = newDk;
            }

            // ✏️ Обновление имени и email
            user.Name = model.Name;
            user.Email = model.Email;
            access.Login = model.Email;

            await _userService.UpdateAsync(user);
            await _accessService.UpdateAsync(access);

            // ✅ Обновляем access.User вручную
            access.User.Name = user.Name;
            access.User.Email = user.Email;
            access.User.Birthdate = user.Birthdate;
            access.User.RegisteredAt = user.RegisteredAt;
            access.User.DeletedAt = user.DeletedAt;

            // 🔁 Обновляем сессию
            var updatedSession = JsonSerializer.Serialize(access);
            HttpContext.Session.SetString("UserAccess", updatedSession);
            _logger.LogInformation("🧪 Сессия обновлена: {Name}", access.User.Name);

            // 🔄 Обновляем ClaimsPrincipal
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Name ?? ""),
                new Claim(ClaimTypes.Email, access.Login ?? ""),
                new Claim(ClaimTypes.Role, access.Role?.Description ?? access.RoleId)
            };

            if (user.Birthdate.HasValue)
            {
                claims.Add(new Claim(ClaimTypes.DateOfBirth, user.Birthdate.Value.ToString("yyyy-MM-dd")));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            // ✅ Обновляем текущий контекст вручную
            HttpContext.User = principal;

            TempData["Message"] = "Профиль успешно обновлён";

            return View("/A3Views/Account/EditProfile.cshtml", new EditProfileModel
            {
                Name = user.Name,
                Email = user.Email
            });
        }
    }
}

