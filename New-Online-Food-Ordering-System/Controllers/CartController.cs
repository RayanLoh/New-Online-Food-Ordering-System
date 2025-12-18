using Microsoft.AspNetCore.Mvc;
using New_Online_Food_Ordering_System.Models;
using New_Online_Food_Ordering_System.Extensions; // 引用我们创建的扩展方法
using static New_Online_Food_Ordering_System.SessionConstants;

namespace New_Online_Food_Ordering_System.Controllers
{
    public class CartController : Controller
    {
        // --- 核心辅助方法：管理 Session ---

        private (string? GuestId, int? TableId) GetSessionIdentifiers()
        {
            var guestId = HttpContext.Session.GetString(GuestIdKey);
            var tableId = HttpContext.Session.GetInt32(TableIdKey);
            return (guestId, tableId);
        }

        private string GetUniqueCartKey(int tableId, string guestId)
        {
            return $"Cart_T{tableId}_G{guestId}";
        }

        private List<CartItem> GetCartFromSession(string cartKey)
        {
            // 使用我们自定义的扩展方法从 Session 读取购物车
            return HttpContext.Session.GetObjectFromJson<List<CartItem>>(cartKey) ?? new List<CartItem>();
        }

        private void SetCartToSession(string cartKey, List<CartItem> cart)
        {
            HttpContext.Session.SetObjectAsJson(cartKey, cart);
        }

        // --- 1. [C]reate: 添加到购物车 ---
        [HttpPost]
        public IActionResult AddToCart([FromBody] CartItem item)
        {
            var (guestId, tableId) = GetSessionIdentifiers();

            // 检查：确保顾客已经选择了桌号
            if (!tableId.HasValue || string.IsNullOrEmpty(guestId))
            {
                // 如果没有桌号，强制用户选择
                return Json(new { success = false, message = "Please select a table before ordering." });
            }

            // 使用复合键读取和存储购物车
            var cartKey = GetUniqueCartKey(tableId.Value, guestId);
            var cart = GetCartFromSession(cartKey);

            if (item == null) return Json(new { success = false, message = "Item is empty" });

            var existing = cart.FirstOrDefault(x => x.Id == item.Id);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                // 注意：这里我们假设 item 对象已经包含了正确的 Name, Price, ImageUrl 等信息
                item.Quantity = 1;
                cart.Add(item);
            }

            SetCartToSession(cartKey, cart); // 存入 Session

            return Json(new { success = true, totalItems = cart.Sum(x => x.Quantity) });
        }

        // --- 2. [R]ead: 获取购物车商品数量 ---
        [HttpGet]
        public IActionResult GetCartCount()
        {
            var (guestId, tableId) = GetSessionIdentifiers();
            if (!tableId.HasValue || string.IsNullOrEmpty(guestId))
            {
                return Json(new { count = 0 }); // 没有 Session/桌号，购物车为空
            }

            var cartKey = GetUniqueCartKey(tableId.Value, guestId);
            var cart = GetCartFromSession(cartKey);

            return Json(new { count = cart.Sum(x => x.Quantity) });
        }

        // --- 3. [U]pdate: 更新数量 ---
        [HttpPost]
        public IActionResult UpdateQuantity([FromBody] UpdateQtyReq req)
        {
            var (guestId, tableId) = GetSessionIdentifiers();
            if (!tableId.HasValue || string.IsNullOrEmpty(guestId))
            {
                return Json(new { success = false, message = "Session expired." });
            }

            var cartKey = GetUniqueCartKey(tableId.Value, guestId);
            var cart = GetCartFromSession(cartKey);

            var item = cart.FirstOrDefault(x => x.Id == req.Id);
            if (item != null)
            {
                item.Quantity += req.Change;
                if (item.Quantity <= 0) cart.Remove(item);
            }

            SetCartToSession(cartKey, cart); // 写回 Session

            return Json(new { success = true });
        }

        // --- 4. [D]elete: 移除商品 ---
        [HttpPost]
        public IActionResult RemoveItem(int id)
        {
            var (guestId, tableId) = GetSessionIdentifiers();
            if (!tableId.HasValue || string.IsNullOrEmpty(guestId))
            {
                return Json(new { success = false, message = "Session expired." });
            }

            var cartKey = GetUniqueCartKey(tableId.Value, guestId);
            var cart = GetCartFromSession(cartKey);

            var item = cart.FirstOrDefault(x => x.Id == id);
            if (item != null) cart.Remove(item);

            SetCartToSession(cartKey, cart); // 写回 Session

            return Json(new { success = true });
        }

        // --- 5. [R]ead: 购物车页面 ---
        public IActionResult Index()
        {
            var (guestId, tableId) = GetSessionIdentifiers();
            if (!tableId.HasValue || string.IsNullOrEmpty(guestId))
            {
                // 如果没有桌号，重定向回主页
                return RedirectToAction("Index", "Home");
            }

            var cartKey = GetUniqueCartKey(tableId.Value, guestId);
            var cart = GetCartFromSession(cartKey);

            // 确保绝对不传 null
            return View(cart);
        }

        public IActionResult Checkout()
        {
            // 调用下方定义的辅助方法
            var (guestId, tableId) = GetSessionIdentifiers();

            if (!tableId.HasValue || string.IsNullOrEmpty(guestId))
            {
                return RedirectToAction("Index");
            }

            // 注意：这里需要引用 static SessionConstants 里的 TableIdKey 和 GuestIdKey
            var cartKey = $"Cart_T{tableId.Value}_G{guestId}";

            // 确保引用了 New_Online_Food_Ordering_System.Extensions
            var cartItems = HttpContext.Session.GetObjectFromJson<List<CartItem>>(cartKey) ?? new List<CartItem>();

            if (!cartItems.Any())
            {
                return RedirectToAction("Index");
            }

            // 计算总价
            decimal totalPrice = cartItems.Sum(item => item.Price * item.Quantity);

            // 存入 ViewBag 传给页面
            ViewBag.TotalPrice = totalPrice;

            return View();
        }
    }

    // 用于接收更新数量的参数的小类（保留）
    public class UpdateQtyReq
    {
        public int Id { get; set; }
        public int Change { get; set; }
    }
}