using System.ComponentModel.DataAnnotations;

namespace RoutePay.Models.ViewModels
{
    public class ResetPasswordViewModel
    {
        public string Id { get; set; } // User ID
        public string Email { get; set; } // Sirf dikhane ke liye

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }
    }
}