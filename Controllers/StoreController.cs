
using GamesShopMVC.Data;
using Microsoft.AspNetCore.Mvc;

namespace GamesShopMVC.Controllers
{
    public class StoreController : Controller
    {

        private readonly GamesShopContext _db;

        public StoreController(GamesShopContext db)
        {
            _db = db;
        }



        
        public IActionResult ShowAll()
        {
          var list = _db.Games.ToList();

            return View(list);
        }
    }
}
