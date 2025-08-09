using GamesShopMVC.Data;
using GamesShopMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace GamesShopMVC.Controllers
{



    public class AdminController : Controller
    {
        private readonly GamesShopContext _db;

        public AdminController(GamesShopContext db)
        {
            _db = db;
        }
        public IActionResult NewGame()
        {
            return View();
        }

        [HttpPost]
        public IActionResult NewGame(Game obj)
        {

            if (obj.Descripton.Length < 50)
            {
                ModelState.AddModelError("Descripton", "Description must be at least 50 characters long.");
            }
            if (!ModelState.IsValid)
            {
                return View(obj);
            }

            _db.Games.Add(obj);
            _db.SaveChanges();
            TempData["AddMessage"] = "Game Added successfully!";
            return RedirectToAction("ShowAll", "Store");
        }

        public IActionResult EditGame(int id)
        {
            if(id==null || id == 0)
            {
                return NotFound();
            }

            Game game = _db.Games.Find(id);

            if (game == null)
            {
                return NotFound();
            }

            return View(game);
        }

        [HttpPost]
        public IActionResult EditGame(Game obj)
        {
            if (!ModelState.IsValid)
            {
                return View(obj);
            }

            _db.Games.Update(obj);
            _db.SaveChanges();
            TempData["UpdatedMessage"] = "Game updated successfully!";
            return RedirectToAction("ShowAll", "Store");
        }

        public IActionResult DeleteGame(int id)
        {
            Game obj = _db.Games.Find(id);

            if (obj == null)
            {
                return NotFound();
            }

            _db.Games.Remove(obj);
            _db.SaveChanges();
            TempData["DeleteMessage"] = "Game Deleted successfully!";
            return RedirectToAction("ShowAll", "Store");
        }
    }
}
