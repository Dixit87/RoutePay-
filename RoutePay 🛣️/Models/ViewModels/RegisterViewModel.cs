using System.ComponentModel.DataAnnotations;

namespace RoutePay.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [Display(Name = "Role")]
        public string SelectedRole { get; set; } // Dropdown se jo Role select hoga
    }
}