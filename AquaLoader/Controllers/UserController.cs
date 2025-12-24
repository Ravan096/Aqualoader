using Microsoft.AspNetCore.Mvc;

namespace AquaLoader.Controllers
{
    [Route("User")]
    public class UserController : Controller
    {
        [HttpGet("Profile")]
        public IActionResult Profile()
        {
            return View();
        }

        [HttpGet("Orders")]
        public IActionResult Orders()
        {
            return View();
        }

        [HttpGet("Wishlist")]
        public IActionResult Wishlist()
        {
            return View();
        }
    }
}
