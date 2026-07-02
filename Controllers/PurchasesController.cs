using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Gaming_store.Data; // Change this to your actual DbContext namespace path if different
using Gaming_store.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Gaming_store.Controllers
{
    public class PurchasesController : Controller
    {
        private readonly AppDbContext _context;

        public PurchasesController(AppDbContext context)
        {
            _context = context;
        }

        // 1. DASHBOARD INDEX: List all historical purchases
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetInt32("al") != null)
            {
                var purchases = await _context.Purchases
                .Include(p => p.User)
                .Include(p => p.PurchaseItems)
                .OrderByDescending(p => p.OrderedAt)
                .ToListAsync();

                return View(purchases);
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }

        // 2. CREATE PURCHASE (GET Form)
        public IActionResult Create()
        {
            // Populate select dropdowns for the view template
            ViewBag.UserId = new SelectList(_context.Users.Where(u => u.Status), "Id", "FirstName");

            // Assuming your Product entity has an 'Id' and 'Title' property based on your ERD
            ViewBag.Products = _context.Products.OrderBy(p => p.title).ToList();

            return View(new PurchaseViewModel());
        }

        // 3. CREATE PURCHASE (POST Form submission)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseViewModel model)
        {
            if (model.Items == null || !model.Items.Any())
            {
                ModelState.AddModelError("", "You must add at least one item to make a purchase.");
            }

            if (ModelState.IsValid)
            {
                // Use a transaction block to ensure master-detail integrity
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // Calculate the grand total from line items on the backend safely
                    decimal grandTotal = model.Items.Sum(item => item.Quantity * item.UnitCost);

                    // 1. Map and save the Master Purchase record
                    var purchase = new Purchase
                    {
                        UserId = model.UserId,
                        OrderedAt = model.OrderedAt,
                        Total = grandTotal
                    };

                    _context.Purchases.Add(purchase);
                    await _context.SaveChangesAsync(); // Generates the new Purchase Id

                    // 2. Map and save individual detail line items
                    foreach (var item in model.Items)
                    {
                        var product = _context.Products.FirstOrDefault(e => e.ID == item.ProductId);
                        if (product != null) {
                            product.stock += item.Quantity;
                        }
                        var purchaseItem = new PurchaseItem
                        {
                            PurchaseId = purchase.Id,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            UnitCost = item.UnitCost
                        };
                        _context.PurchaseItems.Add(purchaseItem);
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync(); // Commit everything permanently to SQL Server

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    ModelState.AddModelError("", "A critical error occurred while executing the database transaction.");
                }
            }

            // Repopulate fields if validation fails
            ViewBag.UserId = new SelectList(_context.Users.Where(u => u.Status), "Id", "FirstName", model.UserId);
            ViewBag.Products = _context.Products.OrderBy(p => p.title).ToList();
            return View(model);
        }
    }
}