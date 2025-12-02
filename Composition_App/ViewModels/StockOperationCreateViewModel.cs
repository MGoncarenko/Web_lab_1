using System.ComponentModel.DataAnnotations;
using Composition_App.Models;

namespace Composition_App.ViewModels
{
    public class StockOperationCreateViewModel
    {
        [Required]
        [Display(Name = "Товар")]
        public int ProductId { get; set; }

        [Required]
        [Display(Name = "Тип операції")]
        public StockOperationType OperationType { get; set; }

        [Required]
        [Range(0, 9999999)]
        [Display(Name = "Кількість")]
        public decimal Quantity { get; set; }

        [MaxLength(2000)]
        [Display(Name = "Коментар")]
        public string? Comment { get; set; }
    }
}
