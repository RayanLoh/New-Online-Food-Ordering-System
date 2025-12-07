using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using New_Online_Food_Ordering_System.Models;
using System.Diagnostics;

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
           return RedirectToAction("Index", "Cart");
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
        public IActionResult Menu(int? tableId)
        {

            // 1. 如果 URL 里有 tableId (说明是刚扫码进来的)
            if (tableId.HasValue)
            {
                // 把它存进 Session ("记在脑子里")
                HttpContext.Session.SetInt32("CurrentTableId", tableId.Value);
            }

            // 2. 从 Session 读取桌号 (为了显示在页面上)
            // 即使刷新页面，Session 还在
            var currentTable = HttpContext.Session.GetInt32("CurrentTableId");
            ViewData["TableId"] = currentTable; // 传给前端显示

            // 1. 创建模拟数据 (以后这里会变成从 AWS RDS 读取)
            List<FoodItem> items = new List<FoodItem>
    {
            new FoodItem { Id = 1, Name = "Neon Burger", Price = 15.99m, ImageUrl = "https://images.unsplash.com/photo-1568901346375-23c9450c58cd" },
            new FoodItem { Id = 2, Name = "Quantum Pizza", Price = 22.50m, ImageUrl = "https://images.unsplash.com/photo-1513104890138-7c749659a591" }
    };

            // 2. 把 items 放进 View() 的括号里
            return View(items);
        }

        public IActionResult Tables()
        {
            // 模拟餐厅有 6 张桌子
            // 以后你可以从 _context.Tables.ToList() 拿数据
            var tables = new List<int> { 1, 2, 3, 4, 5, 6 };
            return View(tables);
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
