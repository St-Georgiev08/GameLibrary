using Microsoft.AspNetCore.Mvc;

namespace Game_Library.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
