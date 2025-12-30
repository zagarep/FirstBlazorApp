using Microsoft.AspNetCore.Mvc;
using TicketTrackingSystem.Data;
using TicketTrackingSystem.Models;

namespace TicketTrackingSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ----------------------- LOGIN (GET) ------------------------
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // ----------------------- LOGIN (POST) ------------------------
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("UserName", user.Name);
                HttpContext.Session.SetString("Role", user.Role);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Message = "Invalid login credentials";
            return View();
        }

        // ----------------------- LOGOUT ------------------------
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
