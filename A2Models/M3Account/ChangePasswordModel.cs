using System.ComponentModel.DataAnnotations;

namespace Iryna501.A2Models.M3Account
{
    public class ChangePasswordModel
    {
        [Required(ErrorMessage = "Введите текущий пароль")]
        public required string CurrentPassword { get; set; }

        [Required(ErrorMessage = "Введите новый пароль")]
        public required string NewPassword { get; set; }

        [Required(ErrorMessage = "Подтвердите новый пароль")]
        [Compare("NewPassword", ErrorMessage = "Пароли не совпадают")]
        public required string ConfirmPassword { get; set; }
    }
}

