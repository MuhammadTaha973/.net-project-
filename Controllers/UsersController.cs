using Gaming_store.Data;
using Gaming_store.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gaming_store.Controllers
{
    public class UsersController : Controller
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Logout()
        {

            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Users");
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(User u)
        {

            var data = _context.Users
                    .AsNoTracking()
                    .FirstOrDefault(x => x.Cnic.Trim() == u.Cnic.Trim() && x.Password == u.Password); if (data != null) {
                HttpContext.Session.SetInt32("al",data.AccessRole);
                HttpContext.Session.SetInt32("id", data.Id);
                if (data.AccessRole == 1)
                {
                    TempData["admin"] = "Wellcom to admin";
                    return RedirectToAction("Create", "Users");
                    
                }
                else if (data.AccessRole == 2) {
                    TempData["product"] = "Welcom to Product panel";
                    return RedirectToAction("ProductDashboard", "ProductDashboard");
                }
            }
            TempData["error"] = "One or more values are incorrect ";
            return View();
        }
        public async Task<IActionResult> Index()

        {
            try
            {
                int? acceslevel = HttpContext.Session.GetInt32("al");

                if (acceslevel == 1)
                {
                    var users = await _context.Users.ToListAsync();
                    return View(users);
                }
                else
                {
                    return RedirectToAction("Login", "Users");
                }
            }
            catch (Exception ex) {
                return RedirectToAction("Login", "Users");
            }
            
            
        }

        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var user = await _context.Users.FirstOrDefaultAsync(m => m.Id == id);
            if (user == null) return NotFound();

            return View(user);
        }

       
        public IActionResult Create()
        {
            try
            {
                int? acceslevel = HttpContext.Session.GetInt32("al");

                if (acceslevel == 1)
                {
                    return View();
                }
                else
                {
                    return RedirectToAction("Login","Users");
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Login","Users");
            }
           

        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FirstName,LastName,Password,ConfirmPassword,EmailId,Cnic,AccessRole,Status,DateOfJoining,Address")] User user)
        {
            if (ModelState.IsValid)
            {
                _context.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

       
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            return View(user);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,Password,ConfirmPassword,EmailId,Cnic,AccessRole,Status,DateOfJoining,Address")] User user)
        {
            if (id != user.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(user);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Users.Any(e => e.Id == user.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var user = await _context.Users.FirstOrDefaultAsync(m => m.Id == id);
            if (user != null)
            {
               if(user.Status==true) {
                    user.Status = false;
               
                }
                else
                {
                    user.Status = true;
                }
                _context.SaveChanges();
                TempData["Success"] = "Status updated  ";
                return RedirectToAction("Index", "Users");
            }
            else
            {
                TempData["error"] = "User not found";
                return RedirectToAction("Index", "Users");
            }
            

            
        }

        
        
    }
}