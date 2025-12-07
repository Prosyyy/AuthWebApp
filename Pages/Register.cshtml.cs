using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AuthWebApp.Pages
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        public RegisterInput? Input { get; set; }  // Может быть null
            
        public class RegisterInput
        {
            [Required(ErrorMessage = "Имя пользователя обязательно")]
            [MinLength(3, ErrorMessage = "Имя пользователя должно содержать минимум 3 символа")]
            [Display(Name = "Имя пользователя")]
            public string? Username { get; set; }  // Добавлен знак ?

            [Required(ErrorMessage = "Email обязателен")]
            [EmailAddress(ErrorMessage = "Некорректный формат email")]
            [Display(Name = "Email")]
            public string? Email { get; set; }  // Добавлен знак ?

            [Required(ErrorMessage = "Пароль обязателен")]
            [MinLength(6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
            [DataType(DataType.Password)]
            [Display(Name = "Пароль")]
            public string? Password { get; set; }  // Добавлен знак ?

            [Required(ErrorMessage = "Подтверждение пароля обязательно")]
            [DataType(DataType.Password)]
            [Display(Name = "Подтверждение пароля")]
            [Compare("Password", ErrorMessage = "Пароли не совпадают")]
            public string? ConfirmPassword { get; set; }  // Добавлен знак ?
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            
            return RedirectToPage("/Login");
        }
    }
}