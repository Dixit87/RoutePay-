using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoutePay.Models
{
    public class Invoice
    {
        [Key]
        public int InvoiceId { get; set; }

        [Required]
        public int ConsignmentId { get; set; }

        [Required, StringLength(20)]
        public string InvoiceNo { get; set; }

        public DateTime InvoiceDate { get; set; } = DateTime.Now;

        public decimal SubTotal { get; set; }

        public decimal GSTPercent { get; set; }

        public decimal GSTAmount { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Generated";
        // Invoice.cs ke andar ye add karein
        [Column(TypeName = "decimal(18, 2)")]
        public decimal ReceivedAmount { get; set; } = 0;


        // Navigation
        public Consignment Consignment { get; set; }

    }
}
