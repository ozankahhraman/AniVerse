using Microsoft.AspNetCore.Mvc;

namespace AniVerse.ViewComponents.HomeViewComponent
{
    public class _HomeScriptComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
