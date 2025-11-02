﻿using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaCube.Web.Data;
using PharmaCube.Web.Models;

namespace PharmaCube.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            // Dashboard metrics
            var lowStockCount = await _context.Medicines.CountAsync(m => m.Quantity < 10);
            var nearExpiryCount = await _context.Medicines
                .CountAsync(m => m.ExpiryDate <= DateTime.UtcNow.Date.AddDays(30));
            
            var todaySales = await _context.Sales
                .Where(s => s.CreatedAtUtc.Date == DateTime.UtcNow.Date)
                .SumAsync(s => (decimal?)s.TotalAmount) ?? 0;
            
            var totalMedicines = await _context.Medicines.CountAsync();
            var totalSuppliers = await _context.Suppliers.CountAsync();

            ViewBag.LowStockCount = lowStockCount;
            ViewBag.NearExpiryCount = nearExpiryCount;
            ViewBag.TodaySales = todaySales;
            ViewBag.TotalMedicines = totalMedicines;
            ViewBag.TotalSuppliers = totalSuppliers;
        }
        
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
