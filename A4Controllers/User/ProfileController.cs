using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Iryna501.A1Data.B5Services.S1Interfaces;

namespace Iryna501.A4Controllers.User
{
    public class ProfileController : Controller
    {
        private readonly I1UserService _userService;
        private readonly I5RequestLogService _logService;

        public ProfileController(I1UserService userService, I5RequestLogService logService)
        {
            _userService = userService;
            _logService = logService;
        }

        [HttpGet]
        public IActionResult Profile()
        {
            return View("/A3Views/User/Profile.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProfile()
        {
            Console.WriteLine("🧪 Метод вызван");

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            if (Guid.TryParse(userId, out var id))
            {
                var success = await _userService.DeleteOwnProfileAsync(id);
                if (success)
                {
                    await _logService.SaveAsync(new()
                    {
                        Method = "POST",
                        StatusCode = 200,
                        Url = "/Profile/DeleteProfile",
                        Username = email,
                        IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                        Timestamp = DateTime.UtcNow,
                        DurationMs = 0
                    });

                    TempData["Message"] = "Ваш аккаунт был удалён.";
                }
                else
                {
                    TempData["Error"] = "Удаление невозможно.";
                }
            }
            else
            {
                TempData["Error"] = "Ошибка идентификации.";
            }

            await HttpContext.SignOutAsync();
            HttpContext.Session.Remove("UserAccess");

            return RedirectToAction("Index", "Home");
        }
    }
}
