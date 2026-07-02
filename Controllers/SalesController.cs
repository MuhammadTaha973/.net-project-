using Gaming_store.Data;
using Gaming_store.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gaming_store.Controllers
{
    public class SalesController : Controller
    {
        private readonly AppDbContext _context;

        public SalesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteSale(List<ProductDashboard> selectedItems)
        {
            // 1. Filter out entries where no quantity was selected (using .Stock based on your ProductDashboard model)
            var validItems = selectedItems?.Where(p => p.Stock > 0).ToList();

            if (validItems == null || !validItems.Any())
            {
                TempData["Error"] = "No products with quantities greater than 0 were selected.";
                return RedirectToAction("ProductDashboard", "ProductDashboard");
            }

            // Begin the database transaction safely using an async block
            using var dbTransaction = await _context.Database.BeginTransactionAsync();

            try
            {
                decimal totalAmount = 0;
                int? id = HttpContext.Session.GetInt32("id");
                
                var sale = new Sale
                {

                    UserId = Convert.ToInt32( id),
                    Total = 0, 
                    SoldAt = DateTime.UtcNow
                };

     
                foreach (var item in validItems)
                {
                    var product = await _context.Products.FirstOrDefaultAsync(p => p.ID == item.ProductId);

                    if (product == null)
                    {
                        await dbTransaction.RollbackAsync(); 
                        TempData["Error"] = $"Product ID {item.ProductId} not found.";
                        return RedirectToAction("ProductDashboard", "ProductDashboard");
                    }

                 
                    if (product.stock < item.Quantity)
                    {
                        await dbTransaction.RollbackAsync(); 
                        TempData["Error"] = $"{product.title} only has {product.stock} item(s) available in stock.";
                        return RedirectToAction("ProductDashboard", "ProductDashboard");
                    }

                    
                    decimal itemTotal = item.Quantity * product.price;
                    totalAmount += itemTotal;

                    
                    product.stock -= item.Quantity;

                    var saleItem = new SaleItem
                    {
                        ProductId = product.ID,
                        Quantity = item.Quantity,
                        UnitPrice = product.price
                    };

                    sale.SaleItems.Add(saleItem);
                }

                
                sale.Total = totalAmount;
                _context.Sales.Add(sale);

               
                var payment = new PaymentTransaction
                {
                    SaleId = sale.Id,
                    Method = "Cash",
                    Amount = totalAmount,
                    PaidAt = DateTime.UtcNow
                };
                _context.PaymentTransactions.Add(payment);

                
                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                TempData["Success"] = "Sale completed successfully.";
                return RedirectToAction("Index", "SalesReport");
            }
            catch (Exception ex)
            {
                
                await dbTransaction.RollbackAsync();
                TempData["Error"] = $"Transaction failed: {ex.Message}";
                return RedirectToAction("ProductDashboard", "ProductDashboard");
            }
        }
    }
}