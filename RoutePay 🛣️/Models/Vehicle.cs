using System;
using System.ComponentModel.DataAnnotations;

namespace RoutePay.Models
{
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }

        [Required, StringLength(20)]
        public string VehicleNumber { get; set; }

        [Required, StringLength(50)]
        public string VehicleType { get; set; }

        public decimal? Capacity { get; set; }

        [StringLength(20)]
        public string FuelType { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}
