using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoutePay.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Required]
        public int InvoiceId { get; set; }
        [ForeignKey("InvoiceId")]
        public Invoice? Invoice { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        [Range(1, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        [Required]
        public string PaymentMode { get; set; } = "Cash"; // Cash, Cheque, Online, UPI

        public string? ReferenceNo { get; set; } // Cheque No or UPI Transaction ID

        public string? Remarks { get; set; }
    }
}