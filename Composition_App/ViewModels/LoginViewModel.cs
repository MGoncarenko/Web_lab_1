using System.ComponentModel.DataAnnotations;

namespace Composition_App.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        [Display(Name = "Логін")]
        public string UserName { get; set; } = null!;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; } = null!;

        [Display(Name = "Запам'ятати мене")]
        public bool RememberMe { get; set; }
    }
}
