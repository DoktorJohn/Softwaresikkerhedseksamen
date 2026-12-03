using System.ComponentModel.DataAnnotations;

#pragma warning disable CS8618 // Non-nullable field is uninitialized. Consider declaring as nullable.
namespace WebGoatCore.ViewModels
{
    public class RegisterViewModel
    {
        [Display(Name = "User Name")]
        [Required(ErrorMessage = "Please enter your user name")]
        [StringLength(64, MinimumLength = 3, ErrorMessage = "The username must be between 3 and 64 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9._@+\-]+$", ErrorMessage = "The username contains invalid characters.")]
        public string Username { get; set; }

        [Display(Name = "E-mail")]
        [Required(ErrorMessage = "Please enter your company email")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(254, ErrorMessage = "The email address cannot exceed 254 characters.")]
        public string Email { get; set; }

        [Display(Name = "Company Name")]
        [Required(ErrorMessage = "Please enter your company name")]
        [StringLength(100, ErrorMessage = "The company name cannot exceed 100 characters.")]
        public string CompanyName { get; set; }

        [Display(Name = "Password")]
        [Required(ErrorMessage = "Please enter your password")]
        [StringLength(128, MinimumLength = 8, ErrorMessage = "The password must be between 8 and 128 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Confirm Password")]
        [Required(ErrorMessage = "Please confirm your password")]
        [StringLength(128, MinimumLength = 8, ErrorMessage = "The password confirmation must be between 8 and 128 characters.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "The password and confirmation password do not match")]
        public string ConfirmedPassword { get; set; }

        [Display(Name = "Address")]
        [StringLength(100, ErrorMessage = "The address cannot exceed 100 characters.")]
        public string? Address { get; set; }

        [Display(Name = "City")]
        [StringLength(100, ErrorMessage = "The city cannot exceed 100 characters.")]
        public string? City { get; set; }

        [Display(Name = "Region/State")]
        [StringLength(100, ErrorMessage = "The region cannot exceed 100 characters.")]
        public string? Region { get; set; }

        [Display(Name = "Postal Code")]
        [DataType(DataType.PostalCode)]
        [StringLength(20, ErrorMessage = "The postal code cannot exceed 20 characters.")]
        public string? PostalCode { get; set; }

        [Display(Name = "Country")]
        [StringLength(100, ErrorMessage = "The country cannot exceed 100 characters.")]
        public string? Country { get; set; }
    }
}
