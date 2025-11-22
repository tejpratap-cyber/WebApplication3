using Microsoft.AspNetCore.Mvc;
using WebApplication3.Data;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var data = _context.Students.ToList();
            return View(data);
        }

        public IActionResult Save()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Save(Student std)
        {
            if (!ModelState.IsValid)
                return View(std);

            _context.Students.Add(std);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
