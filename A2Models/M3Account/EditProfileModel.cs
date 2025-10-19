using System.ComponentModel.DataAnnotations;

namespace Iryna501.A2Models.M3Account
{
    public class EditProfileModel : IValidatableObject
    {
        [Required(ErrorMessage = "Введите имя")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Введите email")]
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        public required string Email { get; set; }

        public string? CurrentPassword { get; set; }

        [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль должен быть не менее 6 символов")]
        public string? NewPassword { get; set; }

        [Compare("NewPassword", ErrorMessage = "Пароли не совпадают")]
        public string? ConfirmPassword { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!string.IsNullOrWhiteSpace(NewPassword) && string.IsNullOrWhiteSpace(CurrentPassword))
            {
                yield return new ValidationResult(
                    "Введите текущий пароль для смены пароля",
                    new[] { nameof(CurrentPassword) });
            }
        }
    }
}
