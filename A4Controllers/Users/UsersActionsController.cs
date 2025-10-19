using Iryna501.A1Data.B5Services.S1Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Iryna501.A4Controllers.Users
{
    [Authorize(Roles = "Admin")]
    public class UsersActionsController : Controller  /*Удаление/восстановление других пользователей*/
    {
        private readonly I1UserService _userService;

        public UsersActionsController(I1UserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var currentEmail = User.FindFirst(ClaimTypes.Email)?.Value?.Trim().ToLower();

            var user = await _userService.GetByIdAsync(id);
            if (user == null)
                return NotFound();

            var targetEmail = user.Email?.Trim().ToLower();
            if (targetEmail == currentEmail)
            {
                TempData["Error"] = "Вы не можете удалить самого себя.";
                return RedirectToAction("Index", "UsersList");
            }

            var roleId = user.Accesses?.FirstOrDefault()?.Role?.Id;
            if (roleId == "Admin")
            {
                TempData["Error"] = "Вы не можете удалить администратора.";
                return RedirectToAction("Index", "UsersList");
            }

            user.DeletedAt = DateTime.UtcNow;

            await _userService.UpdateAsync(user);
            return RedirectToAction("Index", "UsersList");
        }

        [HttpPost]
        public async Task<IActionResult> Restore(Guid id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
                return NotFound();

            user.DeletedAt = null;

            await _userService.UpdateAsync(user);
            return RedirectToAction("Index", "UsersList");
        }
    }
}
