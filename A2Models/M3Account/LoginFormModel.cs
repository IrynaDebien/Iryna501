using System.ComponentModel.DataAnnotations;

namespace Iryna501.A2Models.M3Account
{
    public class LoginFormModel  /*для входа пользователя через обычную HTML-форму*/
    {
        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Пароль обязателен")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }

}
