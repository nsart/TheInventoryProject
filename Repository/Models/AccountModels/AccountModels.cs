using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryRepository.Models.AccountModels
{
    public class RegisterModel
    {
        [Display(Name = "Логін")]
        [Required]
        public string Login { get; set; }
        [Required(ErrorMessage = "Введіть обов'язково Email")]
        [EmailAddress(ErrorMessage = "Email адреса вказана неправильно")]
        
        [Display(Name = "Email")]
        public string Email { get; set; }
        [Display(Name = "Пароль")]
        [UIHint("Password")]
        [MinLength(6)]
        public string Password { get; set; }
        [Display(Name = "Підтвердження паролю")]
        [UIHint("Password")]
        [Compare("Password", ErrorMessage = "Пароль та підтвердження паролю не спвіпадають.")]
        public string ConfirmPassword { get; set; }
    }

    public class LoginModel
    {
        [Display(Name = "Login")]
        [Required]
        public string Login { get; set; }
        [Display(Name = "Password")]
        [UIHint("Password")]
        [Required]
        [MinLength(6)]
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
