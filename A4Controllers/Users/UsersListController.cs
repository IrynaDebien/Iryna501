using Iryna501.A1Data.B5Services.S1Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Iryna501.A1Data.B2Entities;
using System.Security.Claims;

namespace Iryna501.A4Controllers.Users
{
    [Authorize(Roles = "Admin")]
    public class UsersListController : Controller   /*Список пользователей (для админа)*/
    {
        private readonly I1UserService _userService;

        public UsersListController(I1UserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search, string? sort)
        {
            var users = await _userService.GetAllAsync();

            // ✅ Получаем email из ClaimTypes.Email
            var currentEmail = User.FindFirst(ClaimTypes.Email)?.Value?.Trim().ToLower();

            var filteredUsers = new List<E1User>();

            foreach (var user in users)
            {
                var userEmail = user.Email?.Trim().ToLower();

                // ⛔️ Пропускаем текущего пользователя по email
                if (userEmail == currentEmail)
                    continue;

                filteredUsers.Add(user);
            }

            // 🔍 Поиск
            if (!string.IsNullOrWhiteSpace(search))
            {
                filteredUsers = filteredUsers
                    .Where(u => u.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                             || u.Email.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // 📊 Сортировка
            if (sort == "asc")
                filteredUsers = filteredUsers.OrderBy(u => u.RegisteredAt).ToList();
            else if (sort == "desc")
                filteredUsers = filteredUsers.OrderByDescending(u => u.RegisteredAt).ToList();

            return View("/A3Views/Admin/UsersList.cshtml", filteredUsers);
        }
    }
}
