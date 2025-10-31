using AniVerse.Data.Context;
using AniVerse.Data.Entity;
using AniVerse.Repostories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace AniVerse.Controllers
{
    public class CategoryController : Controller
    {
        CategoryRepository categoryRepository = new CategoryRepository();
        Context _context = new Context();
        public IActionResult Index(int page=1)
        {
            
            var categories = categoryRepository.TList().ToPagedList(page,5);
            return View(categories);
        }
        [HttpGet]
        public IActionResult AddCategory()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddCategory(Category ct)
        {
            ModelState.Remove("Movies");
            if (!ModelState.IsValid)
            {
                return View(ct);
            } 
            ct.Status = true;
            categoryRepository.TAdd(ct);
            return RedirectToAction("Index");
        }

        public IActionResult RemoveCategory(int id)
        {
            var x = categoryRepository.TGet(id);
            if (x.Status == false)
            {
                x.Status = true;
            }
            else
            {
                x.Status = false;
            }
            categoryRepository.TUpdate(x);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult UpdateCategory(int id)
        {
            var category = categoryRepository.TGet(id);
            Category ct = new Category()
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                CategoryDescription = category.CategoryDescription
            };
            return View(ct);
        }

        [HttpPost]
        public IActionResult UpdateCategory(Category ct)
        {
            var category = categoryRepository.TGet(ct.CategoryId);
            if (category == null)
            {
                return NotFound(); // veya uygun bir hata sayfası
            }

            category.CategoryName = ct.CategoryName;
            category.CategoryDescription = ct.CategoryDescription;
            category.Status = true;
            categoryRepository.TUpdate(category);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            if(id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .Include(c => c.Movies)
                .FirstOrDefaultAsync(m => m.CategoryId == id);

            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }
    }
}
