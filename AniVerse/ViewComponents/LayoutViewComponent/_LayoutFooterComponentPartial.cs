using Microsoft.AspNetCore.Mvc;

namespace AniVerse.ViewComponents.LayoutViewComponent
{
    public class _LayoutFooterComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
