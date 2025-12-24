using Microsoft.AspNetCore.Mvc;

namespace AquaLoader.Controllers
{
    [Route("Product")]
    public class ProductController : Controller
    {
        [HttpGet("Detail/{id}")]
        public IActionResult Detail( int id )
        {
            return View();
        }
    }
}
