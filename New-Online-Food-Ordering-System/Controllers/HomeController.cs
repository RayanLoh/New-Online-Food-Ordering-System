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

        // HomeController.cs 内部

        public IActionResult Checkout()
        {
            // 调用下方定义的辅助方法
            var (guestId, tableId) = GetSessionIdentifiers();

            if (!tableId.HasValue || string.IsNullOrEmpty(guestId))
            {
                return RedirectToAction("Index", "Home");
            }

            // 注意：这里需要引用 static SessionConstants 里的 TableIdKey 和 GuestIdKey
            var cartKey = $"Cart_T{tableId.Value}_G{guestId}";

            // 确保引用了 New_Online_Food_Ordering_System.Extensions
            var cartItems = HttpContext.Session.GetObjectFromJson<List<CartItem>>(cartKey) ?? new List<CartItem>();

            if (!cartItems.Any())
            {
                return RedirectToAction("Index", "Cart", "Cart"); // 明确跳回 Cart 控制器的 Index
            }

            // 计算总价
            decimal totalPrice = cartItems.Sum(item => item.Price * item.Quantity);

            // 存入 ViewBag 传给页面
            ViewBag.TotalPrice = totalPrice;

            return View();
        }

        // 🟢 必须把这个方法也复制到 HomeController 类里面
        private (string? GuestId, int? TableId) GetSessionIdentifiers()
        {
            // 这里使用你 static 导入的常量
            var guestId = HttpContext.Session.GetString(New_Online_Food_Ordering_System.SessionConstants.GuestIdKey);
            var tableId = HttpContext.Session.GetInt32(New_Online_Food_Ordering_System.SessionConstants.TableIdKey);
            return (guestId, tableId);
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
