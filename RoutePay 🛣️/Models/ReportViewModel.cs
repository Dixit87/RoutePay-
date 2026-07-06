using System;
using System.Collections.Generic;

namespace RoutePay.Models.ViewModels // Namespace dhyan se dekhna
{
    public class FinancialReportViewModel
    {
        // Filter Data
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        // Summary Cards
        public decimal TotalRevenue { get; set; }  // Total Invoices
        public decimal TotalExpense { get; set; }  // Total Kharcha
        public decimal NetProfit { get; set; }     // Revenue - Expense

        // Charts ya Table ke liye details (Optional)
        public int TotalTrips { get; set; }
    }
}