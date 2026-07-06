using RoutePay.Models;

namespace RoutePay.Models.ViewModels
{
    public class InvoicePrintViewModel
    {
        public Invoice Invoice { get; set; }        // Bill ka Data
        public CompanySettings Company { get; set; } // Company ka Logo/Address
    }
}