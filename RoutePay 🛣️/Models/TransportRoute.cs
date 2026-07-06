using System;
using System.ComponentModel.DataAnnotations;

namespace RoutePay.Models
{
    public class TransportRoute
    {
        [Key]
        public int RouteId { get; set; }

        [Required, StringLength(100)]
        public string FromCity { get; set; }

        [Required, StringLength(100)]
        public string ToCity { get; set; } 

        public decimal? DistanceKm { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}
