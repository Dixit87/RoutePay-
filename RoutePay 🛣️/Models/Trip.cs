using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoutePay.Models
{
    public class Trip
    {
        [Key]
        public int TripId { get; set; }

        [Display(Name = "Trip No")]
        public string TripNo { get; set; } // e.g. TRP-2026-001

        [Required]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Now;

        [Display(Name = "End Date")]
        public DateTime? EndDate { get; set; }

        // Links
        [Required]
        [Display(Name = "Vehicle")]
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; }

        [Required]
        [Display(Name = "Driver")]
        public int DriverId { get; set; }
        public Driver Driver { get; set; }

        // Odometer Logic
        [Display(Name = "Start Odometer (KM)")]
        public double StartKm { get; set; }

        [Display(Name = "End Odometer (KM)")]
        public double EndKm { get; set; }

        [Display(Name = "Total Km Run")]
        public double TotalKm => (EndKm > StartKm) ? (EndKm - StartKm) : 0;

        [Display(Name = "Vehicle Average (KMPL)")]
        public double Mileage { get; set; }

        [Display(Name = "Driver Advance (₹)")]
        public decimal AdvanceAmount { get; set; } // Cash given to driver


        // Status: "Planned", "In-Transit", "Completed"
        public string Status { get; set; } = "In-Transit";

        // Lists
        public List<TripExpense> TripExpenses { get; set; }
        public List<Consignment> Consignments { get; set; }
    }
}