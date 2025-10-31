using AniVerse.Repostories;
using Microsoft.AspNetCore.Mvc;

namespace AniVerse.ViewComponents.HomeViewComponent
{
    public class _HomeSliderComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            MovieRepository movieRepository = new MovieRepository();
            var movies = movieRepository.TList();
            return View(movies);
        }
    }
}
