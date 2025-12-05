using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using New_Online_Food_Ordering_System.Models;

namespace New_Online_Food_Ordering_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Account()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Cart()
        {
            return View();
        }

        public IActionResult Checkout()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Menu()
        {
            // 1. 创建模拟数据 (以后这里会变成从 AWS RDS 读取)
            List<FoodItem> items = new List<FoodItem>
    {
            new FoodItem { Id = 1, Name = "Neon Burger", Price = 15.99m, ImageUrl = "https://images.unsplash.com/photo-1568901346375-23c9450c58cd" },
            new FoodItem { Id = 2, Name = "Quantum Pizza", Price = 22.50m, ImageUrl = "https://images.unsplash.com/photo-1513104890138-7c749659a591" }
    };

            // 2. 把 items 放进 View() 的括号里
            return View(items);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
