using Composition_App.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Composition_App.Models
{
    public class StockOperation
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        [Required]
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        [Required]
        public StockOperationType OperationType { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,3)")]
        public decimal QuantityChange { get; set; }

        [MaxLength(2000)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(18,3)")]
        public decimal? StockAfterOperation { get; set; }
    }
}
