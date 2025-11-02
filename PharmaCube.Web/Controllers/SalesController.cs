using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaCube.Web.Data;
using PharmaCube.Web.Models.Domain;
using PharmaCube.Web.Models.ViewModels;

namespace PharmaCube.Web.Controllers
{
    [Authorize]
    public class SalesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SalesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Sales/POS
        public IActionResult POS()
        {
            return View(new POSViewModel());
        }

        // API: Search medicines for autocomplete
        [HttpGet]
        public async Task<IActionResult> SearchMedicines(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return Json(new List<MedicineSearchResult>());

            var medicines = await _context.Medicines
                .Where(m => m.Name.Contains(term) && m.Quantity > 0)
                .Select(m => new MedicineSearchResult
                {
                    Id = m.Id,
                    Name = m.Name,
                    BatchNumber = m.BatchNumber,
                    Quantity = m.Quantity,
                    UnitPrice = m.UnitPrice
                })
                .Take(10)
                .ToListAsync();

            return Json(medicines);
        }

        // API: Get medicine details by ID
        [HttpGet]
        public async Task<IActionResult> GetMedicine(int id)
        {
            var medicine = await _context.Medicines
                .Where(m => m.Id == id)
                .Select(m => new MedicineSearchResult
                {
                    Id = m.Id,
                    Name = m.Name,
                    BatchNumber = m.BatchNumber,
                    Quantity = m.Quantity,
                    UnitPrice = m.UnitPrice
                })
                .FirstOrDefaultAsync();

            if (medicine == null)
                return NotFound();

            return Json(medicine);
        }

        // POST: Sales/FinalizeSale
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FinalizeSale([FromForm] string? customerName, [FromForm] string cartItemsJson)
        {
            if (string.IsNullOrWhiteSpace(cartItemsJson))
            {
                TempData["Error"] = "Cart is empty. Please add items before finalizing.";
                return RedirectToAction(nameof(POS));
            }

            var cartItems = System.Text.Json.JsonSerializer.Deserialize<List<CartItem>>(cartItemsJson);
            
            if (cartItems == null || !cartItems.Any())
            {
                TempData["Error"] = "Cart is empty. Please add items before finalizing.";
                return RedirectToAction(nameof(POS));
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var sale = new Sale
                {
                    CustomerName = customerName,
                    CreatedAtUtc = DateTime.UtcNow,
                    Items = new List<SaleItem>()
                };

                decimal totalAmount = 0;

                foreach (var item in cartItems)
                {
                    var medicine = await _context.Medicines.FindAsync(item.MedicineId);
                    
                    if (medicine == null)
                        throw new Exception($"Medicine with ID {item.MedicineId} not found.");

                    if (medicine.Quantity < item.Quantity)
                        throw new Exception($"Insufficient stock for {medicine.Name}. Available: {medicine.Quantity}");

                    // Decrement medicine quantity
                    medicine.Quantity -= item.Quantity;
                    medicine.UpdatedAtUtc = DateTime.UtcNow;
                    _context.Medicines.Update(medicine);
                    
                    // Log the change for debugging
                    Console.WriteLine($"Updating medicine ID {medicine.Id}: Quantity from {medicine.Quantity + item.Quantity} to {medicine.Quantity}");

                    var saleItem = new SaleItem
                    {
                        MedicineId = medicine.Id,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        LineTotal = item.Quantity * item.UnitPrice
                    };

                    sale.Items.Add(saleItem);
                    totalAmount += saleItem.LineTotal;
                }

                sale.TotalAmount = totalAmount;
                _context.Sales.Add(sale);
                
                // Log before saving
                Console.WriteLine($"Saving changes for {cartItems.Count} items");
                var savedChanges = await _context.SaveChangesAsync();
                Console.WriteLine($"Saved {savedChanges} changes");
                
                await transaction.CommitAsync();

                TempData["Success"] = $"Sale completed successfully! Total: {totalAmount:C}";
                return RedirectToAction(nameof(Receipt), new { id = sale.Id });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Error processing sale: {ex}");
                TempData["Error"] = $"Error processing sale: {ex.Message}";
                return RedirectToAction(nameof(POS));
            }
        }

        // GET: Sales/Receipt/5
        public async Task<IActionResult> Receipt(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.Items).ThenInclude(si => si.Medicine)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null) return NotFound();
            return View(sale);
        }

        // GET: Sales/Reports
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reports(DateTime? startDate, DateTime? endDate)
        {
            if (!startDate.HasValue)
                startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            
            if (!endDate.HasValue)
                endDate = DateTime.Now.Date.AddDays(1).AddTicks(-1);

            var sales = await _context.Sales
                .Include(s => s.Items).ThenInclude(si => si.Medicine)
                .Where(s => s.CreatedAtUtc >= startDate && s.CreatedAtUtc <= endDate)
                .OrderByDescending(s => s.CreatedAtUtc)
                .ToListAsync();

            ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");
            ViewBag.TotalRevenue = sales.Sum(s => s.TotalAmount);
            ViewBag.TotalSales = sales.Count;

            return View(sales);
        }

        // GET: Sales/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sale = await _context.Sales
                .Include(s => s.Items)
                    .ThenInclude(si => si.Medicine)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (sale == null)
            {
                return NotFound();
            }

            return View(sale);
        }

        // POST: Sales/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.Items)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
            {
                return NotFound();
            }

            // Begin transaction to ensure data consistency
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                // First, delete all sale items
                _context.SaleItems.RemoveRange(sale.Items);
                
                // Then delete the sale itself
                _context.Sales.Remove(sale);
                
                // Save changes
                await _context.SaveChangesAsync();
                
                // Commit transaction
                await transaction.CommitAsync();
                
                TempData["Success"] = "Sale record deleted successfully.";
            }
            catch (Exception ex)
            {
                // Rollback transaction on error
                await transaction.RollbackAsync();
                
                // Log error and show user-friendly message
                Console.WriteLine($"Error deleting sale: {ex}");
                TempData["Error"] = "An error occurred while deleting the sale record.";
            }

            return RedirectToAction(nameof(Reports));
        }
    }
}
