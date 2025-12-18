using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using New_Online_Food_Ordering_System.Data;
using New_Online_Food_Ordering_System.Extensions;
using New_Online_Food_Ordering_System.Models;
using System.Diagnostics;
using static New_Online_Food_Ordering_System.SessionConstants;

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
            var availableTables = _context.Tables.ToList();

            return View(availableTables);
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

        public IActionResult Contact()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Menu(int? tableId)
        {
            // 1. 如果 URL 传了 ID，存进 Session
            if (tableId.HasValue)
            {
                HttpContext.Session.SetInt32(TableIdKey, tableId.Value);
            }

            // 2. 🟢 核心修正：不管 URL 有没有传 ID，都从 Session 拿一次
            // 这样即便重定向过来不带参数，也能拿到之前存的 ID
            var currentTableId = HttpContext.Session.GetInt32(TableIdKey);

            // 3. 只要 Session 有 ID，就去查名字
            if (currentTableId.HasValue)
            {
                var table = await _context.Tables
                                          .FirstOrDefaultAsync(t => t.Id == currentTableId.Value);

                if (table != null)
                {
                    ViewData["TableName"] = table.Name;
                }
            }

            if (string.IsNullOrEmpty(HttpContext.Session.GetString(GuestIdKey)))
            {
                // 生成一个唯一的临时 ID
                HttpContext.Session.SetString(GuestIdKey, Guid.NewGuid().ToString().Substring(0, 8));
            }

            if (tableId == null)
            {
                // 商业逻辑：没选桌子不给看菜单，跳回选桌页面，并给个提示
                TempData["Warning"] = "Please select a table before browsing the menu.";
                return RedirectToAction("SelectTable");
            }

            // 4. 加载菜单项
            var items = await _context.MenuItems
                                      .Where(i => i.IsAvailable)
                                      .ToListAsync();

            return View(items);
        }

        public IActionResult Tables()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SetTable([FromBody] TableRequest request) // 使用类接收
        {
            if (request != null && request.TableId > 0)
            {
                HttpContext.Session.SetInt32(TableIdKey, request.TableId);
                return Json(new { success = true });
            }
            return Json(new { success = false, message = "Invalid Table ID" });
        }

        public class TableRequest
        {
            public int TableId { get; set; }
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
