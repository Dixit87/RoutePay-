using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoutePay.Models
{
    public class Consignment
    {
        [Key]
        public int ConsignmentId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int RouteId { get; set; }

        [Required]
        public int VehicleId { get; set; }

        [Required]
        public decimal DistanceKm { get; set; }

     
        public decimal RatePerKm { get; set; }

     
        public decimal FreightAmount { get; set; }

        public DateTime ConsignmentDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;
  
        public int? TripId { get; set; } 

        [ForeignKey("TripId")]
        public Trip? Trip { get; set; }
        // Consignment.cs ke andar
        public string? PODImage { get; set; }

        [Display(Name = "Weight (KG)")]
        public double WeightKg { get; set; } = 0;

        [Display(Name = "Total Packages")]
        public int TotalPackages { get; set; } = 0;

        [StringLength(200)]
        public string? MaterialDescription { get; set; }

        // Navigation
        public Customer? Customer { get; set; }
        public TransportRoute? Route { get; set; }
        public Vehicle? Vehicle { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now; 
        public int? InvoiceId { get; set; }
        [ForeignKey("InvoiceId")]
        public Invoice? Invoice { get; set; }
    }
}
