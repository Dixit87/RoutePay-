using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoutePay.Models
{
    public class Expense
    {
        [Key]
        public int ExpenseId { get; set; }

        public DateTime ExpenseDate { get; set; } = DateTime.Now;

        [Required]
        public string Category { get; set; } // e.g. Diesel, Repair, Salary, Toll, Other

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Amount { get; set; }

        // --- Vehicle Linking (Optional) ---
        // Kuch kharche (Diesel) Gadi ke hote hain, Kuch (Office Rent) Gadi ke nahi hote.
        // Isliye 'VehicleId' ko Nullable (int?) rakha hai.
        public int? VehicleId { get; set; }

        [ForeignKey("VehicleId")]
        public Vehicle? Vehicle { get; set; }

        public string? Description { get; set; } // Extra details (e.g. "Oil Change", "Driver Rahul")
    }
}