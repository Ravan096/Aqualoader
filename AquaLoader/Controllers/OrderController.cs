using Microsoft.AspNetCore.Mvc;

namespace AquaLoader.Controllers
{
    
    public class OrderController : Controller
    {
        
        public IActionResult Checkout()
        {
            return View();
        }
    }
}
