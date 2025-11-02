using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PharmaCube.Web.Data;
using PharmaCube.Web.Models.Domain;

namespace PharmaCube.Web.Controllers
{
    [Authorize]
    public class MedicinesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 20;

        public MedicinesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Medicines
        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            var query = _context.Medicines
                .Include(m => m.Supplier)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(m => m.Name.Contains(search));
            }

            var totalItems = await query.CountAsync();
            var items = await query
                .OrderBy(m => m.Name)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

            return View(items);
        }

        // GET: Medicines/LowStock?threshold=10
        public async Task<IActionResult> LowStock(int threshold = 10)
        {
            var items = await _context.Medicines
                .Include(m => m.Supplier)
                .Where(m => m.Quantity < threshold)
                .OrderBy(m => m.Quantity)
                .ToListAsync();
            ViewBag.Threshold = threshold;
            return View(items);
        }

        // GET: Medicines/NearExpiry?days=30
        public async Task<IActionResult> NearExpiry(int days = 30)
        {
            var cutoff = DateTime.UtcNow.Date.AddDays(days);
            var items = await _context.Medicines
                .Include(m => m.Supplier)
                .Where(m => m.ExpiryDate <= cutoff)
                .OrderBy(m => m.ExpiryDate)
                .ToListAsync();
            ViewBag.Days = days;
            ViewBag.Cutoff = cutoff.ToString("yyyy-MM-dd");
            return View(items);
        }

        // GET: Medicines/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var medicine = await _context.Medicines
                .Include(m => m.Supplier)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (medicine == null) return NotFound();

            return View(medicine);
        }

        // GET: Medicines/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "Id", "Name");
            return View();
        }

        // POST: Medicines/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Name,BatchNumber,SupplierId,Quantity,ExpiryDate,UnitPrice")] Medicine medicine)
        {
            if (ModelState.IsValid)
            {
                _context.Add(medicine);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "Id", "Name", medicine.SupplierId);
            return View(medicine);
        }

        // GET: Medicines/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine == null) return NotFound();
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "Id", "Name", medicine.SupplierId);
            return View(medicine);
        }

        // POST: Medicines/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,BatchNumber,SupplierId,Quantity,ExpiryDate,UnitPrice")] Medicine medicine)
        {
            if (id != medicine.Id) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewData["SupplierId"] = new SelectList(_context.Suppliers, "Id", "Name", medicine.SupplierId);
                return View(medicine);
            }

            try
            {
                medicine.UpdatedAtUtc = DateTime.UtcNow;
                _context.Update(medicine);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Medicines.Any(e => e.Id == id)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Medicines/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var medicine = await _context.Medicines.Include(m => m.Supplier).FirstOrDefaultAsync(m => m.Id == id);
            if (medicine == null) return NotFound();
            return View(medicine);
        }

        // POST: Medicines/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine != null)
            {
                _context.Medicines.Remove(medicine);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
