using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [Route("")]
    public class HomeController : Controller
    {
        //[HttpGet]
        //[HttpGet("index")]
        //[HttpGet("home")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
