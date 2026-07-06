namespace RoutePay.Models.ViewModels
{
    public class DashboardViewModel
    {
        // --- ADMIN ONLY DATA ---
        public decimal TotalRevenue { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal NetProfit { get; set; }
        public decimal PendingCollections { get; set; }

        // --- COMMON DATA (Sabke liye) ---
        public int TotalConsignments { get; set; }
        public int TotalVehicles { get; set; }
        public int ActiveCustomers { get; set; }

        // Recent 5 Bookings ki list
        public List<Consignment> RecentConsignments { get; set; }
    }
}