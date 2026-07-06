using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoutePay.Models
{
    public class TripExpense
    {
        [Key]
        public int ExpenseId { get; set; }

        public int TripId { get; set; }

        [ForeignKey("TripId")]
        public Trip? Trip { get; set; }

        [Required]
        [Display(Name = "Expense Type")]
        public string ExpenseType { get; set; } 

        [Required]
        public decimal Amount { get; set; }

        public DateTime ExpenseDate { get; set; } = DateTime.Now;   

        public string Note { get; set; } 
    }
}