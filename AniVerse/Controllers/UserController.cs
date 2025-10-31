using AniVerse.Data.Context;
using AniVerse.Data.Entity;
using AniVerse.Repostories;
using Microsoft.AspNetCore.Mvc;
using X.PagedList.Extensions;

namespace AniVerse.Controllers
{
    public class UserController : Controller
    {
        UserRepository userRepository = new UserRepository();
        Context _context = new Context();
        public IActionResult Index(int page = 1)
        {

            var categories = userRepository.TList().ToPagedList(page, 5);
            return View(categories);
        }
        [HttpGet]
        public IActionResult AddUser()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddUser(User user)
        {
            ModelState.Remove("Movies");
            if (!ModelState.IsValid)
            {
                return View(user);
            }
            userRepository.TAdd(user);
            return RedirectToAction("Index");
        }

        public IActionResult RemoveUser(int id)
        {
            var x = userRepository.TGet(id);
            if (x.Status == false)
            {
                x.Status = true;
            }
            else
            {
                x.Status = false;
            }
            userRepository.TUpdate(x);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult UpdateUser(int id)
        {
            var user = userRepository.TGet(id);
            User usr = new User()
            {
                UserId = user.UserId,
                UserName = user.UserName,
                UserPassword = user.UserPassword,
                UserRole = user.UserRole
            };
            return View(usr);
        }

        [HttpPost]
        public IActionResult UpdateUser(User usr)
        {
            var user = userRepository.TGet(usr.UserId);
            if (user == null)
            {
                return NotFound(); 
            }

            user.UserName = usr.UserName;
            user.UserPassword = usr.UserPassword;
            user.Status = true;
            userRepository.TUpdate(user);
            return RedirectToAction("Index");
        }
    }
}
