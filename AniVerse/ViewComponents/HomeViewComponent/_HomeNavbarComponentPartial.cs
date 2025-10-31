using Microsoft.AspNetCore.Mvc;

namespace AniVerse.ViewComponents.HomeViewComponent
{
    public class _HomeNavbarComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }

    }
}
