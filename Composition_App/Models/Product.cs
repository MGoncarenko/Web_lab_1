using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Composition_App.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Артикул")]
        public string Sku { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        [Display(Name = "Назва товару")]
        public string Name { get; set; } = null!;

        [MaxLength(2000)]
        [Display(Name = "Опис")]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Одиниця виміру")]
        public UnitOfMeasure UnitOfMeasure { get; set; }

        [Required]
        [Range(0, 9999999)]
        [Column(TypeName = "decimal(18,3)")]
        [Display(Name = "Залишок на складі")]
        public decimal StockQuantity { get; set; }

        [Required]
        [Range(0, 9999999)]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Ціна")]
        public decimal Price { get; set; }

        [Required]
        [MaxLength(10)]
        [Display(Name = "Валюта")]
        public string Currency { get; set; } = "UAH";

        [MaxLength(500)]
        [Display(Name = "Зображення (шлях)")]
        public string? ImagePath { get; set; }

        [Display(Name = "Активний")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Створено")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Оновлено")]
        public DateTime? UpdatedAt { get; set; }

        public ICollection<StockOperation> StockOperations { get; set; }
            = new List<StockOperation>();
    }
}
