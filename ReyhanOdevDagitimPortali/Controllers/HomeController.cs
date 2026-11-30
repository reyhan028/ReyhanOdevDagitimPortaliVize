using Microsoft.AspNetCore.Mvc;

namespace ReyhanOdevDagitimPortali.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Admin");
            }
            return RedirectToAction("Login", "Account");
        }
    }
}
