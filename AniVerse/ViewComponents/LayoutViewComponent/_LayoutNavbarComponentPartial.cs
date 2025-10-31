using Microsoft.AspNetCore.Mvc;

namespace AniVerse.ViewComponents.LayoutViewComponent
{
    public class _LayoutNavbarComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
