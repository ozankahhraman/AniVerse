using AniVerse.Repostories;
using Microsoft.AspNetCore.Mvc;

namespace AniVerse.ViewComponents.HomeViewComponent
{
    public class _HomeSidebarComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            CategoryRepository categoryRepository = new CategoryRepository();
            var categories = categoryRepository.TList();
            return View(categories);
        }
    }
}
