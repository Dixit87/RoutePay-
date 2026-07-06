namespace RoutePay.Models.ViewModels
{
    public class VehicleStatsViewModel
    {
        public string VehicleNumber { get; set; }
        public string VehicleType { get; set; } // Truck / Tempo

        public decimal TotalIncome { get; set; }  // Maal bhade se kamai
        public decimal TotalExpense { get; set; } // Diesel, Repair, Salary

        public decimal NetProfit { get; set; }    // Income - Expense
    }
}