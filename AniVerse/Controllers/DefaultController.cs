using Microsoft.AspNetCore.Mvc;

namespace AniVerse.Controllers
{
    public class DefaultController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
