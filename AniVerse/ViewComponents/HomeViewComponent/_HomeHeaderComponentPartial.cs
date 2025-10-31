using Microsoft.AspNetCore.Mvc;

namespace AniVerse.ViewComponents.HomeViewComponent
{
    public class _HomeHeaderComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
