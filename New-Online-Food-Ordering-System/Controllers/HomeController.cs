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
            // 1. 获取当前 Session 中的桌号
            var sessionTableId = HttpContext.Session.GetInt32(TableIdKey);

            // 2. 如果 URL 传了新 ID，更新 Session
            if (tableId.HasValue)
            {
                HttpContext.Session.SetInt32(TableIdKey, tableId.Value);
                sessionTableId = tableId.Value;
            }

            // 3. 🔴 关键修正：如果 URL 没传 ID，但 Session 里有，就继续使用 Session 的 ID
            // 这样从 Cart 回来时，由于 Session 还在，就不会被拦截
            if (tableId == null && sessionTableId != null)
            {
                tableId = sessionTableId;
            }

            // 4. 只有当 URL 和 Session 都没有桌号时，才跳回首页
            if (tableId == null)
            {
                TempData["Warning"] = "Please select a table before browsing the menu.";
                return RedirectToAction("Index", "Home");
            }

            // --- 后续查询逻辑保持不变 ---
            var table = await _context.Tables.FirstOrDefaultAsync(t => t.Id == tableId.Value);
            if (table != null)
            {
                ViewData["TableName"] = table.Name;
            }

            // 生成临时 Guest ID
            if (string.IsNullOrEmpty(HttpContext.Session.GetString(GuestIdKey)))
            {
                HttpContext.Session.SetString(GuestIdKey, Guid.NewGuid().ToString().Substring(0, 8));
            }

            var items = await _context.MenuItems.Where(i => i.IsAvailable).ToListAsync();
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
