using Microsoft.AspNetCore.Mvc;

namespace AniVerse.ViewComponents.LayoutViewComponent
{
    public class _LayoutScriptComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
