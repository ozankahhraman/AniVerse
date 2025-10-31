using Microsoft.AspNetCore.Mvc;

namespace AniVerse.ViewComponents.HomeViewComponent
{
    public class _HomeHeadComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
