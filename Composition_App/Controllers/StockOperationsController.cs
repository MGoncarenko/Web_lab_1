using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Composition_App.Data;
using Composition_App.Models;
using Composition_App.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Composition_App.Controllers
{
    [Authorize]
    public class StockOperationsController : Controller
    {
        private readonly AppDbContext _context;

        public StockOperationsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: StockOperations
        public async Task<IActionResult> Index()
        {
            var ops = await _context.StockOperations
                .Include(o => o.Product)
                .Include(o => o.Employee)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return View(ops);
        }

        // GET: StockOperations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var op = await _context.StockOperations
                .Include(o => o.Product)
                .Include(o => o.Employee)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (op == null) return NotFound();

            return View(op);
        }

        // GET: StockOperations/Create
        public async Task<IActionResult> Create()
        {
            await FillProductsDropDown();
            return View(new StockOperationCreateViewModel());
        }

        // POST: StockOperations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StockOperationCreateViewModel model)
        {
            var employeeIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(employeeIdStr, out var employeeId))
            {
                return Forbid();
            }

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == model.ProductId);
            if (product == null)
            {
                ModelState.AddModelError(nameof(StockOperationCreateViewModel.ProductId), "Товар не знайдено.");
            }

            if (model.OperationType != StockOperationType.Adjustment && model.Quantity <= 0)
            {
                ModelState.AddModelError(nameof(StockOperationCreateViewModel.Quantity),
                    "Для цього типу операції кількість має бути більше 0.");
            }

            if (model.OperationType == StockOperationType.Adjustment && model.Quantity < 0)
            {
                ModelState.AddModelError(nameof(StockOperationCreateViewModel.Quantity),
                    "Для корекції кількість не може бути від’ємною.");
            }

            if (!ModelState.IsValid)
            {
                await FillProductsDropDown(model.ProductId);
                return View(model);
            }

            bool requiresInteger = product!.UnitOfMeasure is UnitOfMeasure.Piece or UnitOfMeasure.Package;
            if (requiresInteger && decimal.Truncate(model.Quantity) != model.Quantity)
            {
                ModelState.AddModelError(nameof(StockOperationCreateViewModel.Quantity),
                    "Для шт/упаковки кількість має бути цілим числом.");
            }

            if (!ModelState.IsValid)
            {
                await FillProductsDropDown(model.ProductId);
                return View(model);
            }

            decimal delta = model.OperationType switch
            {
                StockOperationType.Incoming => model.Quantity,
                StockOperationType.Outgoing => -model.Quantity,
                StockOperationType.WriteOff => -model.Quantity,
                StockOperationType.Adjustment => model.Quantity - product.StockQuantity,
                _ => 0
            };

            decimal newStock = product.StockQuantity + delta;

            if (newStock < 0)
            {
                ModelState.AddModelError(nameof(StockOperationCreateViewModel.Quantity),
                    $"Недостатньо залишку. Поточний: {product.StockQuantity:0.###}");
                await FillProductsDropDown(model.ProductId);
                return View(model);
            }

            if (requiresInteger && decimal.Truncate(newStock) != newStock)
            {
                ModelState.AddModelError(nameof(StockOperationCreateViewModel.Quantity),
                    "Результуючий залишок для шт/упаковки має бути цілим числом.");
                await FillProductsDropDown(model.ProductId);
                return View(model);
            }

            product.StockQuantity = newStock;
            product.UpdatedAt = DateTime.UtcNow;

            var op = new StockOperation
            {
                ProductId = product.Id,
                EmployeeId = employeeId,
                OperationType = model.OperationType,
                QuantityChange = delta,
                Comment = string.IsNullOrWhiteSpace(model.Comment) ? null : model.Comment.Trim(),
                CreatedAt = DateTime.UtcNow,
                StockAfterOperation = newStock
            };

            _context.StockOperations.Add(op);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var op = await _context.StockOperations
                .Include(o => o.Product)
                .Include(o => o.Employee)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (op == null) return NotFound();

            return View(op);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var op = await _context.StockOperations
                .Include(o => o.Product)
                .Include(o => o.Employee)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (op == null) return RedirectToAction(nameof(Index));

            var lastId = await _context.StockOperations
                .Where(o => o.ProductId == op.ProductId)
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Select(o => o.Id)
                .FirstAsync();

            if (op.Id != lastId)
            {
                ModelState.AddModelError(string.Empty, "Можна видалити тільки останню операцію для цього товару.");
                return View("Delete", op);
            }

            op.Product.StockQuantity = op.Product.StockQuantity - op.QuantityChange;
            op.Product.UpdatedAt = DateTime.UtcNow;

            _context.StockOperations.Remove(op);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task FillProductsDropDown(int? selectedId = null)
        {
            var products = await _context.Products
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();

            var items = products.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.Sku} — {p.Name} (залишок: {p.StockQuantity:0.###})"
            }).ToList();

            ViewBag.ProductId = new SelectList(items, "Value", "Text", selectedId?.ToString());
        }
    }
}
