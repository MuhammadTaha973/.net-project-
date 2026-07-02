using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Gaming_store.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Gaming_store.Controllers
{
	public class SalesReportController : Controller
	{
		private readonly AppDbContext _context;

		public SalesReportController(AppDbContext context)
		{
			_context = context;
		}


		public async Task<IActionResult> Index()
		{
            if (HttpContext.Session.GetInt32("al") != null)
            {
                var reportData = await _context.SaleItems
				.Include(si => si.Sale)
				.Include(si => si.Product)
				.OrderByDescending(si => si.Sale.SoldAt)
				.ToListAsync();

			
			ViewBag.TotalRevenue = reportData.Sum(si => si.Quantity * si.UnitPrice);
			ViewBag.TotalItemsSold = reportData.Sum(si => si.Quantity);
			ViewBag.TotalTransactions = reportData.Select(si => si.SaleId).Distinct().Count();

				return View(reportData);
			}
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }
	}
}