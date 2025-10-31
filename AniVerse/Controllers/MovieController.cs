using AniVerse.Data.Context;
using AniVerse.Data.Entity;
using AniVerse.Repostories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace AniVerse.Controllers
{
    public class MovieController : Controller
    {
        MovieRepository movieRepository = new MovieRepository();
        Context db = new Context();
        public IActionResult Index(int page=1)
        {
            var movies = movieRepository.GetList().ToPagedList(page,5);
            return View(movies);
        }
        [HttpGet]
        public IActionResult AddMovie()
        {
            var categories = db.Categories.Where(c => c.Status == true).ToList();
            ViewBag.Categories = categories;
            return View();
        }
        [HttpPost]
        public IActionResult AddMovie(Movie movie, int[] selectedCatecoryIds)
        {
            ModelState.Remove("Categories");
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = db.Categories.Where(c => c.Status == true).ToList();
                return View(movie);
            }
            movie.Categories = new List<Category>();

            if (selectedCatecoryIds != null)
            {
                foreach (var id in selectedCatecoryIds)
                {
                    var cat = db.Categories.Find(id); // DbContext zaten track ediyor
                    if (cat != null)
                    {
                        movie.Categories.Add(cat); // navigation property’e ekle
                    }
                }
            }

            // Yeni Movie entity’sini sadece movie tablosuna ekle
            movie.Status = true;
            db.Movies.Add(movie);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult RemoveMovie(int id)
        {
            var x = movieRepository.TGet(id);
            if (x.Status == false)
            {
                x.Status = true;
            }
            else
            {
                x.Status = false;
            }
            movieRepository.TUpdate(x);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult UpdateMovie(int id)
        {
            var movie = db.Movies.Include(m=> m.Categories).FirstOrDefault(m => m.MovieId == id);

            if (movie == null)
            {
                return NotFound();
            }   
            var categories = db.Categories.Where(c => c.Status == true).ToList();
            ViewBag.Categories = categories;
            ViewBag.SelectedCategoryIds = movie.Categories.Select(c => c.CategoryId).ToArray();
            return View(movie);
        }
        [HttpPost]
        public IActionResult UpdateMovie(Movie movie , int[] selectedCategoryIds)
        {
            if (!ModelState.IsValid)
            {
                var categories = db.Categories.Where(c => c.Status == true).ToList();
                ViewBag.Categories = categories;
                ViewBag.SelectedCategoryIds = selectedCategoryIds;
                return View(movie);
            }
            var existingMovie = db.Movies.Include(m => m.Categories).FirstOrDefault(m => m.MovieId == movie.MovieId);
            if (existingMovie == null)
            {
                return NotFound();
            }
            existingMovie.MovieName = movie.MovieName;
            existingMovie.MovieDescription = movie.MovieDescription;
            existingMovie.MovieDate = movie.MovieDate;
            existingMovie.MovieProducer = movie.MovieProducer;
            existingMovie.MovieImageUrl = movie.MovieImageUrl;
            existingMovie.MovieParts = movie.MovieParts;
            existingMovie.MoviePoints = movie.MoviePoints;
            existingMovie.Status = true;
            existingMovie.Categories.Clear();
            if (selectedCategoryIds != null)
            {
                foreach (var id in selectedCategoryIds)
                {
                    var cat = db.Categories.Find(id);
                    if (cat != null)
                    {
                        existingMovie.Categories.Add(cat);
                    }
                }
            }
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
