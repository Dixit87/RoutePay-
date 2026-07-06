using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // Ye namespace zaroori hai
using RoutePay.Models;
using System.Collections.Generic;

namespace RoutePay.Data
{
    public class RoutePayDbContext : IdentityDbContext
    {
        public RoutePayDbContext(DbContextOptions<RoutePayDbContext> options)
            : base(options)
        {
        }

        // Aapke DbSets (Jo aapne bheje the)
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<TransportRoute> Routes { get; set; }
        public DbSet<RateChart> RateCharts { get; set; }
        public DbSet<Consignment> Consignments { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<TripExpense> TripExpenses { get; set; }
        public DbSet<FreightRate> FreightRates { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<CompanySettings> CompanySettings { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Ye line ab kaam karegi kyunki humne 'IdentityDbContext' inherit kiya hai
            base.OnModelCreating(builder);
        }
    }
}