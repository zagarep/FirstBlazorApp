using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketTrackingSystem.Data;
using TicketTrackingSystem.Models;

namespace TicketTrackingSystem.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ---------------------- DASHBOARD -----------------------
        public IActionResult Index()
        {
            // Check login
            var loginCheck = CheckLogin();
            if (loginCheck != null) return loginCheck;

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Tickets created by logged-in user
            var myTickets = _context.Tickets
                .Include(t => t.AssignedToUser)
                .Where(t => t.CreatedBy == userId)
                .ToList();

            // Tickets assigned to logged-in user
            var assignedTickets = _context.Tickets
                .Include(t => t.CreatedByUser)
                .Where(t => t.AssignedTo == userId)
                .ToList();

            // Fill ViewModel
            var model = new DashboardViewModel
            {
                MyTicketsCount = myTickets.Count,
                AssignedTicketsCount = assignedTickets.Count,
                MyTickets = myTickets,
                AssignedTickets = assignedTickets
            };

            return View(model);
        }
    }
}
