using System.ComponentModel.DataAnnotations;
using Composition_App.Models;

namespace Composition_App.ViewModels
{
    public class EmployeeCreateViewModel
    {
        [Required]
        [MaxLength(200)]
        [Display(Name = "ПІБ")]
        public string FullName { get; set; } = null!;

        [MaxLength(200)]
        [EmailAddress]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Логін")]
        public string UserName { get; set; } = null!;

        [Required]
        [DataType(DataType.Password)]
        [MinLength(4)]
        [Display(Name = "Пароль")]
        public string Password { get; set; } = null!;

        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Паролі не співпадають.")]
        [Display(Name = "Повторіть пароль")]
        public string ConfirmPassword { get; set; } = null!;

        [Required]
        [Display(Name = "Роль")]
        public EmployeeRole Role { get; set; } = EmployeeRole.Staff;

        [Display(Name = "Активний")]
        public bool IsActive { get; set; } = true;
    }
}
