namespace RoutePay.Models.ViewModels
{
    public class CustomerDueViewModel
    {
        public string CustomerName { get; set; }
        public string MobileNumber { get; set; }
        public decimal TotalBilled { get; set; }    // Kul bill kitne ka bana
        public decimal TotalReceived { get; set; }  // Kul kitna paisa aaya
        public decimal PendingAmount { get; set; }  // Baki (Udhaari)
    }
}