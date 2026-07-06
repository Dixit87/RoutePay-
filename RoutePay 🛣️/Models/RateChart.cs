using System;
using System.ComponentModel.DataAnnotations;

namespace RoutePay.Models
{
    public class RateChart
    {
        [Key]
        public int RateChartId { get; set; }

        [Required]
        public int? RouteId { get; set; }

        [Required]
        public int VehicleId { get; set; }

        [Required]
        public decimal RatePerKm { get; set; }

        public decimal? MinFreight { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedOn { get; set; } = DateTime.Now;

    
        public TransportRoute? Route { get; set; }
        public Vehicle? Vehicle { get; set; }

    }
}
