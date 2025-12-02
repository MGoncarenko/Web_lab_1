using System.ComponentModel.DataAnnotations;

namespace Composition_App.Models
{
    public enum UnitOfMeasure
    {
        // поштучні (тільки цілі значення)
        Piece = 1,        // шт
        Package = 2,      // упаковка

        // вагові / об’ємні
        Kilogram = 10,    // кг
        Gram = 11,        // г
        Liter = 20,       // л
        Milliliter = 21   // мл
    }

    public enum EmployeeRole
    {
        Admin = 1,
        Staff = 2
    }

    public enum StockOperationType
    {
        [Display(Name = "Надходження")]
        Incoming = 1,

        [Display(Name = "Відвантаження")]
        Outgoing = 2,

        [Display(Name = "Списання")]
        WriteOff = 3,

        [Display(Name = "Корекція")]
        Adjustment = 4 
    }

}
