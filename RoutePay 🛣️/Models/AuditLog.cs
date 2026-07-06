using System;
using System.ComponentModel.DataAnnotations;

namespace RoutePay.Models
{
    public class AuditLog
    {
        [Key]
        public int Id { get; set; }

        public string? UserName { get; set; }  // ? lagaya (Nullable)
        public string? Action { get; set; }    // ? lagaya
        public string? Module { get; set; }    // ? lagaya
        public string? Description { get; set; } // ? lagaya

        public DateTime? Timestamp { get; set; } = DateTime.Now; // ? lagaya

        public string? IPAddress { get; set; } // 👈 YE SABSE ZAROORI HAI (? lagaya)
    }
}