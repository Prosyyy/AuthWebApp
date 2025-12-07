using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AuthWebApp.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public LoginInput? Input { get; set; }  // Может быть null

        public class LoginInput
        {
            [Required(ErrorMessage = "Поле обязательно для заполнения")]
            [Display(Name = "Email или имя пользователя")]
            public string? UsernameOrEmail { get; set; } 

            [Required(ErrorMessage = "Поле обязательно для заполнения")]
            [DataType(DataType.Password)]
            [Display(Name = "Пароль")]
            public string? Password { get; set; } 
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

            
            return RedirectToPage("/Index");
        }
    }
}