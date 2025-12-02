using Composition_App.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Composition_App.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = null!;

        [MaxLength(200)]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [MaxLength(100)]
        public string UserName { get; set; } = null!;

        [Required]
        [MaxLength(500)]
        public string PasswordHash { get; set; } = null!;

        [Required]
        public EmployeeRole Role { get; set; } = EmployeeRole.Staff;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }

        public ICollection<StockOperation> StockOperations { get; set; }
            = new List<StockOperation>();
    }
}
