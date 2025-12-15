using Microsoft.AspNetCore.Mvc;
using New_Online_Food_Ordering_System.Data;
using New_Online_Food_Ordering_System.Models;
using System.Diagnostics;

namespace New_Online_Food_Ordering_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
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
            // 1. Session 逻辑 (保持不变)
            if (tableId.HasValue)
            {
                HttpContext.Session.SetInt32("CurrentTableId", tableId.Value);
            }

            var currentTable = HttpContext.Session.GetInt32("CurrentTableId");
            ViewData["TableId"] = currentTable; // 传给前端显示

            // ===============================================
            // 🚀 3. 关键修改：从 RDS 读取数据
            // ===============================================
            // 从数据库的 MenuItems 表中获取所有数据，并筛选出 isAvailable=true 的项目
            List<FoodItem> items = _context.MenuItems
                                          .Where(i => i.IsAvailable == true) // 根据 JSON 数据过滤
                                          .ToList();

            // 2. 把 items (现在是数据库里的真实数据) 放进 View() 的括号里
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
