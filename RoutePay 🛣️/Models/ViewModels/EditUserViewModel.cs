using System.ComponentModel.DataAnnotations;

namespace RoutePay.Models.ViewModels
{
    public class EditUserViewModel
    {
        public string Id { get; set; } // User ko pehchanne ke liye

        [Display(Name = "Email / Username")]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Role")]
        public string SelectedRole { get; set; } // Dropdown value
    }
}