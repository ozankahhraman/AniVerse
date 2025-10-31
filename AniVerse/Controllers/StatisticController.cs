using AniVerse.Data.Context;
using Microsoft.AspNetCore.Mvc;

namespace AniVerse.Controllers
{
    public class StatisticController : Controller
    {
        Context db = new Context();
        public IActionResult Index()
        {
            var movieCount = db.Movies.Count();
            var categoryCount = db.Categories.Count();
            var userCount = db.Users.Count();
            ViewBag.movieCount = movieCount;
            ViewBag.categoryCount = categoryCount;
            ViewBag.userCount = userCount;
            return View();
        }
    }
}
