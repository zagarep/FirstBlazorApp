using Microsoft.AspNetCore.Mvc;

namespace TicketTrackingSystem.Controllers
{
    public class BaseController : Controller
    {
        protected bool IsLoggedIn()
        {
            return HttpContext.Session.GetInt32("UserId") != null;
        }

        protected IActionResult CheckLogin()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return null;
        }
    }
}
