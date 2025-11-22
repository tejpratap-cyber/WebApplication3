using Microsoft.AspNetCore.Mvc;
using WebApplication3.Data;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ---------- LOGIN GET ----------
        public IActionResult Login()
        {
            return View();
        }

        // ---------- LOGIN POST ----------
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users
                               .FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid email or password!";
                return View();
            }

            // Create session
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserName", user.FullName);

            return RedirectToAction("Dashboard");
        }

        // ---------- SIGNUP PAGE ----------
        public IActionResult Register()
        {
            return View();
        }

        // ---------- SIGNUP POST ----------
        [HttpPost]
        public IActionResult Register(User user)
        {
            if (!ModelState.IsValid)
                return View(user);

            var exists = _context.Users.FirstOrDefault(u => u.Email == user.Email);

            if (exists != null)
            {
                ViewBag.Error = "Account already exists. Please login.";
                return View();
            }

            _context.Users.Add(user);
            _context.SaveChanges();

            TempData["Success"] = "Account created successfully. Now login!";
            return RedirectToAction("Login");
        }

        // ---------- DASHBOARD ----------
        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
                return RedirectToAction("Login");

            return View();
        }

        // ---------- LOGOUT ----------
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
