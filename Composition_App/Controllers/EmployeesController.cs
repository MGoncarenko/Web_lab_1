using System;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using Composition_App.Data;
using Composition_App.Models;
using Composition_App.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Composition_App.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeesController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees
                .OrderByDescending(e => e.IsActive)
                .ThenBy(e => e.FullName)
                .ToListAsync();

            return View(employees);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
            if (employee == null) return NotFound();

            return View(employee);
        }

        public IActionResult Create()
        {
            return View(new EmployeeCreateViewModel
            {
                IsActive = true,
                Role = EmployeeRole.Staff
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeCreateViewModel model)
        {
            if (await _context.Employees.AnyAsync(e => e.UserName == model.UserName))
            {
                ModelState.AddModelError(nameof(EmployeeCreateViewModel.UserName), "Такий логін вже існує.");
            }

            if (!ModelState.IsValid)
                return View(model);

            var employee = new Employee
            {
                FullName = model.FullName.Trim(),
                Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
                UserName = model.UserName.Trim(),
                PasswordHash = model.Password,
                Role = model.Role,
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            var model = new EmployeeEditViewModel
            {
                Id = employee.Id,
                FullName = employee.FullName,
                Email = employee.Email,
                UserName = employee.UserName,
                Role = employee.Role,
                IsActive = employee.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeeEditViewModel model)
        {
            if (id != model.Id) return NotFound();

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            if (await _context.Employees.AnyAsync(e => e.UserName == model.UserName && e.Id != id))
            {
                ModelState.AddModelError(nameof(EmployeeEditViewModel.UserName), "Такий логін вже існує.");
            }

            if (!string.IsNullOrWhiteSpace(model.Password) || !string.IsNullOrWhiteSpace(model.ConfirmPassword))
            {
                if (string.IsNullOrWhiteSpace(model.Password))
                    ModelState.AddModelError(nameof(EmployeeEditViewModel.Password), "Введіть новий пароль.");

                if (string.IsNullOrWhiteSpace(model.ConfirmPassword))
                    ModelState.AddModelError(nameof(EmployeeEditViewModel.ConfirmPassword), "Повторіть пароль.");
            }

            if (!ModelState.IsValid)
                return View(model);

            employee.FullName = model.FullName.Trim();
            employee.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
            employee.UserName = model.UserName.Trim();
            employee.Role = model.Role;
            employee.IsActive = model.IsActive;

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                employee.PasswordHash = model.Password;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
            if (employee == null) return NotFound();

            var currentIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (employee.IsActive
                && employee.Role == EmployeeRole.Admin
                && int.TryParse(currentIdStr, out var currentId)
                && employee.Id == currentId)
            {
                var activeAdminsCount = await _context.Employees.CountAsync(e => e.IsActive && e.Role == EmployeeRole.Admin);
                if (activeAdminsCount <= 1)
                {
                    ViewBag.CannotDelete = true;
                    ViewBag.CannotDeleteReason = "Ви не можете деактивувати останнього адміністратора системи.";
                }
            }

            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return RedirectToAction(nameof(Index));

            var currentIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (employee.IsActive
                && employee.Role == EmployeeRole.Admin
                && int.TryParse(currentIdStr, out var currentId)
                && employee.Id == currentId)
            {
                var activeAdminsCount = await _context.Employees.CountAsync(e => e.IsActive && e.Role == EmployeeRole.Admin);
                if (activeAdminsCount <= 1)
                {
                    TempData["Error"] = "Ви не можете деактивувати останнього адміністратора системи.";
                    return RedirectToAction(nameof(Delete), new { id });
                }
            }

            employee.IsActive = false;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}
