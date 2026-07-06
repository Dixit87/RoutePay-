using System.ComponentModel.DataAnnotations;

namespace RoutePay.Models
{
    public class CompanySettings
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Company Name")]
        public string CompanyName { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Display(Name = "GST Number")]
        public string GSTNo { get; set; }

        [Display(Name = "Company Logo")]
        public string LogoPath { get; set; } // Image ka naam yahan save hoga

        // --- Invoice Configuration ---
        [Display(Name = "Invoice Prefix")]
        public string InvoicePrefix { get; set; } = "INV"; // e.g. "RP-"

        [Display(Name = "Start Invoice No")]
        public int CurrentInvoiceNo { get; set; } = 1; // e.g. 101
    }
}