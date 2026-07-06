using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoutePay.Models
{
    public class FreightRate
    {
        [Key]
        public int RateId { get; set; }

        // Kis Customer ke liye ye rate hai?
        [Required]
        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }

        // Kis Route ke liye ye rate hai?
        [Required]
        public int RouteId { get; set; }
        [ForeignKey("RouteId")]
        public TransportRoute? Route { get; set; }

        // Rate ka Type kya hai?
        // Options: "Fixed", "PerKG", "PerKM", "PerQuintal"
        [Required]
        public string RateType { get; set; } = "Fixed";

        // Rate kitna hai? (e.g. 2.50 per KG or 5000 Fixed)
        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal BaseRate { get; set; }

        // Kam se kam kitna lena hai? (Minimum Charge)
        [Column(TypeName = "decimal(18, 2)")]
        public decimal MinimumCharge { get; set; } = 0;

        public bool IsActive { get; set; } = true;
    }
}