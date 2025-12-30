using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketTrackingSystem.Data;
using TicketTrackingSystem.Models;

namespace TicketTrackingSystem.Controllers
{
    public class TicketController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public TicketController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ----------------------- LIST ALL TICKETS ------------------------
        public IActionResult Index()
        {
            var loginCheck = CheckLogin();
            if (loginCheck != null) return loginCheck;

            var tickets = _context.Tickets
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .ToList();

            return View(tickets);
        }

        // ----------------------- CREATE (GET) ------------------------
        [HttpGet]
        public IActionResult Create()
        {
            var loginCheck = CheckLogin();
            if (loginCheck != null) return loginCheck;

            return View();
        }

        // ----------------------- CREATE (POST) ------------------------
        [HttpPost]
        public IActionResult Create(Ticket model)
        {
            var loginCheck = CheckLogin();
            if (loginCheck != null) return loginCheck;

            if (ModelState.IsValid)
            {
                var userId = HttpContext.Session.GetInt32("UserId").Value;
                if (userId == null)
                {
                    TempData["Error"] = "Session expired. Please login again.";
                    return RedirectToAction("Login", "Account");
                }

                model.CreatedDate = DateTime.Now;
                model.CreatedBy = userId;
                model.Status = "Open";

                _context.Tickets.Add(model);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(model);
        }

        // ----------------------- EDIT (GET) ------------------------
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var loginCheck = CheckLogin();
            if (loginCheck != null) return loginCheck;

            var ticket = _context.Tickets.Find(id);
            if (ticket == null) return NotFound();

            return View(ticket);
        }

        // ----------------------- EDIT (POST) ------------------------
        [HttpPost]
        public IActionResult Edit(Ticket model)
        {
            var loginCheck = CheckLogin();
            if (loginCheck != null) return loginCheck;

            if (ModelState.IsValid)
            {
                var existingTicket = _context.Tickets.Find(model.TicketId);
                if (existingTicket == null) return NotFound();

                // Update only editable fields
                existingTicket.Title = model.Title;
                existingTicket.Description = model.Description;
                existingTicket.AssignedTo = model.AssignedTo;
                existingTicket.Status = model.Status;
                existingTicket.Priority = model.Priority;

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(model);
        }

        // ----------------------- DELETE ------------------------
        public IActionResult Delete(int id)
        {
            var loginCheck = CheckLogin();
            if (loginCheck != null) return loginCheck;

            var ticket = _context.Tickets.Find(id);
            if (ticket == null) return NotFound();

            _context.Tickets.Remove(ticket);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // ----------------------- DETAILS ------------------------
        public IActionResult Details(int id)
        {
            var ticket = _context.Tickets
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .FirstOrDefault(t => t.TicketId == id);

            if (ticket == null) return NotFound();

            return View(ticket);
        }
    }
}
