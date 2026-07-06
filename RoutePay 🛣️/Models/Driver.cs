using System;
using System.ComponentModel.DataAnnotations;

namespace RoutePay.Models
{
    public class Driver
    {
        [Key]
        public int DriverId { get; set; }

        [Required, StringLength(150)]
        public string DriverName { get; set; }

        [Required, StringLength(15)]
        public string Phone { get; set; }

        [RegularExpression(@"^[A-Z]{2}[0-9]{2}[0-9]{4}[0-9]{6,7}$",
           ErrorMessage = "Invalid Driving License Number")]
        public string LicenseNumber { get; set; }

        public DateTime? LicenseExpiry { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}
