using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Composition_App.Data;
using Composition_App.Models;
using Composition_App.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Composition_App.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Reports
        public async Task<IActionResult> Index()
        {
            const int days = 30;
            const int topLimit = 10;

            var startDateUtc = DateTime.UtcNow.Date.AddDays(-(days - 1)); // включно з сьогоднішнім днем

            var dailyRaw = await _context.StockOperations
                .AsNoTracking()
                .Where(o => o.CreatedAt >= startDateUtc)
                .GroupBy(o => new { Date = o.CreatedAt.Date, o.OperationType })
                .Select(g => new { g.Key.Date, g.Key.OperationType, Count = g.Count() })
                .ToListAsync();

            var byType = dailyRaw
                .GroupBy(x => x.OperationType)
                .ToDictionary(
                    g => g.Key,
                    g => g.ToDictionary(x => x.Date, x => x.Count)
                );

            int GetCount(StockOperationType type, DateTime date)
            {
                return byType.TryGetValue(type, out var dict) && dict.TryGetValue(date, out var c) ? c : 0;
            }

            var dailyLabels = new List<string>(days);
            var incoming = new List<int>(days);
            var outgoing = new List<int>(days);
            var writeOff = new List<int>(days);
            var adjustment = new List<int>(days);

            for (int i = 0; i < days; i++)
            {
                var d = startDateUtc.AddDays(i);
                dailyLabels.Add(d.ToString("dd.MM"));

                incoming.Add(GetCount(StockOperationType.Incoming, d));
                outgoing.Add(GetCount(StockOperationType.Outgoing, d));
                writeOff.Add(GetCount(StockOperationType.WriteOff, d));
                adjustment.Add(GetCount(StockOperationType.Adjustment, d));
            }

            // 2) Топ товарів за продажем (Outgoing) за період
            var topSales = await (
                from o in _context.StockOperations.AsNoTracking()
                join p in _context.Products.AsNoTracking() on o.ProductId equals p.Id
                where o.CreatedAt >= startDateUtc && o.OperationType == StockOperationType.Outgoing
                group o by new { p.Id, p.Name } into g
                select new
                {
                    g.Key.Name,
                    Qty = g.Sum(x => Math.Abs(x.QuantityChange))
                }
            )
            .OrderByDescending(x => x.Qty)
            .Take(topLimit)
            .ToListAsync();

            var vm = new ReportsViewModel
            {
                Days = days,
                TopLimit = topLimit,
                DailyLabels = dailyLabels,
                DailyIncomingCounts = incoming,
                DailyOutgoingCounts = outgoing,
                DailyWriteOffCounts = writeOff,
                DailyAdjustmentCounts = adjustment,
                TopProductLabels = topSales.Select(x => x.Name).ToList(),
                TopProductQuantities = topSales.Select(x => x.Qty).ToList()
            };

            return View(vm);
        }
    }
}
