using Gaming_store.Data;
using Gaming_store.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gaming_store.Controllers
{
    public class ProductDashboardController : Controller
    {
        public readonly AppDbContext _db;
        public ProductDashboardController(AppDbContext db)
        {
            _db = db;
        }
        public IActionResult InsertG()
        {
            
            return View("InsertGenre");
        }
        [HttpPost]
        public IActionResult InsertGenre(ProductDashboard p)
        {
            Genre g = new Genre();
            g.Title = p.Genre;
            _db.Genres.Add(g);
            _db.SaveChanges();
            return View("InsertGenre", p);
        }
        [HttpPost]
        public IActionResult Insert(ProductDashboard p)
        {
            
            Product pr = new Product();
            pr.price = p.Price;
            pr.title = p.Title;
            pr.stock = p.Stock;
            pr.rating = p.Rating;
            pr.GenreId = p.Genreid;
            
                _db.Products.Add(pr);
                _db.SaveChanges();
                return Insert();
            
        }
        public IActionResult Insert()
        {

            if (HttpContext.Session.GetInt32("al") !=null) {
                ProductDashboard p = new ProductDashboard();
                p.Genres = _db.Genres.ToList();
                return View(p); }
            else
            {
                return RedirectToAction("Login", "Users");
            }

        }

        public IActionResult ProductDashBoard()
        {

            try
            {
                if (HttpContext.Session.GetInt32("al") != null)
                {

                    // Query the database, bring in the related Genre table, and transform it
                    IEnumerable<ProductDashboard> productRows = _db.Products
                    .Select(p => new ProductDashboard
                    {
                        ProductId = p.ID,
                        Title = p.title,
                        Price = p.price,
                        Stock = p.stock,
                        Rating = p.rating,

                        // If a product doesn't have a genre, fallback gracefully to "No Genre"
                        Genre = p.Genre != null ? p.Genre.Title : "No Genre"
                    })
                    .ToList();


                    // Pass the perfectly shaped list over to your View page

                    return View("ProductDashBoard", productRows);
                }
                else
                {
                    return RedirectToAction("Login", "Users");
                }
            }
            catch (Exception ex) {
                return View("ProductDashBoard");
            }

        }
        

    }
}
