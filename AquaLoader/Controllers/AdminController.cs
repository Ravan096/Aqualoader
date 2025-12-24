using Microsoft.AspNetCore.Mvc;

namespace AquaLoader.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
