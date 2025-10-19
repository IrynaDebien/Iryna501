using Iryna501.A1Data.B5Services.S1Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Iryna501.A4Controllers.Users
{
    [Authorize(Roles = "Admin")]
    public class ProfileUsersController : Controller   /*Просмотр чужого профиля (для админа)*/
    {
        private readonly I1UserService _userService;

        public ProfileUsersController(I1UserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> ViewProfile(string login)
        {
            if (string.IsNullOrWhiteSpace(login))
                return BadRequest("Параметр login обязателен.");

            var normalizedEmail = login.Trim().ToLower();
            var user = await _userService.GetByEmailAsync(normalizedEmail);
            if (user == null)
                return NotFound();

            return View("/A3Views/Admin/UsersProfile.cshtml", user);
        }

    }
}

