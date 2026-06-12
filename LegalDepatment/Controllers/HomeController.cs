using Microsoft.AspNetCore.Mvc;


namespace LegalDepatment.Controllers
    {
        public class HomeController : Controller
        {
            // GET: /
            public IActionResult Index()
            {
                return View();
            }

            // GET: /Home/Privacy
            public IActionResult Privacy()
            {
                return View();
            }

            // GET: /Home/About — نبذة عن المنظومة
            public IActionResult About()
            {
                return View();
            }

            // GET: /Home/Error
            public IActionResult Error()
            {
                return View();
            }
        }
    }

