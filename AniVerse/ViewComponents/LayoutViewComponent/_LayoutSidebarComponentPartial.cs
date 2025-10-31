using Microsoft.AspNetCore.Mvc;

namespace AniVerse.ViewComponents.LayoutViewComponent
{
    public class _LayoutSidebarComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
