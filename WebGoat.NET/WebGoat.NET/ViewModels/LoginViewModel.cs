using System.ComponentModel.DataAnnotations;

#pragma warning disable CS8618 // Non-nullable field is uninitialized. Consider declaring as nullable.
namespace WebGoatCore.ViewModels
{
    public class LoginViewModel
    {
        [Display(Name = "User Name")]
        [Required(ErrorMessage = "Please enter your username")]
        [StringLength(64, MinimumLength = 3, ErrorMessage = "The username must be between 3 and 64 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9._@+\-]+$", ErrorMessage = "The username contains invalid characters.")]
        public string Username { get; set; }

        [Display(Name = "Password")]
        [Required(ErrorMessage = "Please enter your password")]
        [StringLength(128, ErrorMessage = "The password cannot exceed 128 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
