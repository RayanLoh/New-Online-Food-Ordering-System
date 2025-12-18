using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using New_Online_Food_Ordering_System.Data;
using New_Online_Food_Ordering_System.Extensions;
using New_Online_Food_Ordering_System.Models;
using static New_Online_Food_Ordering_System.SessionConstants;

namespace New_Online_Food_Ordering_System.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        // --- 核心功能：下订单并支付确认 ---
        [HttpPost]
        public async Task<IActionResult> PlaceOrder()
        {
            var (guestId, tableId) = GetSessionIdentifiers();

            // 如果读不到，返回 JSON 错误
            if (!tableId.HasValue || string.IsNullOrEmpty(guestId))
                return Json(new { success = false, message = "Session expired, please re-select table." });

            var cartKey = $"Cart_T{tableId.Value}_G{guestId}";
            var cartItems = GetCartFromSession(cartKey);

            if (cartItems == null || !cartItems.Any())
            {
                return Json(new { success = false, message = "Your cart is empty." });
            }

            var table = await _context.Tables.FirstOrDefaultAsync(t => t.Id == tableId.Value);

            var newOrder = new Order
            {
                TableId = tableId.Value,
                TableName = table!.Name,
                OrderTime = DateTime.Now,
                Status = "Paid",
                TotalPrice = cartItems.Sum(i => i.Price * i.Quantity),
                // 将购物车项转化为数据库订单项
                OrderItems = cartItems.Select(ci => new OrderItem
                {
                    FoodItemId = ci.Id,
                    Quantity = ci.Quantity,
                    Price = ci.Price
                }).ToList()
            };

            // 🟢 修正：即便没找到，也返回 JSON
            if (table == null)
            {
                return Json(new { success = false, message = $"Table not found. Session has TableId: {tableId.Value}" });
            }

            // ... 创建 Order 对象逻辑保持不变 ...

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    _context.Orders.Add(newOrder);
                    await _context.SaveChangesAsync();

                    table.CurrentOrderId = null;
                    _context.Tables.Update(table);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    // 🟢 确保在所有数据库操作完成后再删除 Session
                    HttpContext.Session.Remove(cartKey);
                    //HttpContext.Session.Remove(TableIdKey);

                    // 如果是 AJAX 请求，建议返回 JSON 告知跳转地址
                    return Json(new { success = true, redirectUrl = Url.Action("OrderConfirmation", new { orderId = newOrder.Id }) });
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();

                    // 🟢 关键：获取最深层的报错信息（比如：哪一列不能为 NULL）
                    var detailedError = ex.InnerException?.Message ?? ex.Message;

                    return Json(new { success = false, message = "Database Error: " + detailedError });
                }
            }
        }

        // --- 订单成功展示页 ---
        [HttpGet]
        public async Task<IActionResult> OrderConfirmation(int orderId)
        {
            // 加载订单及其包含的菜品信息
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.FoodItem)
                .Include(o => o.Table)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) return NotFound();

            return View(order);
        }

        // --- 内部辅助方法 ---
        private (string? GuestId, int? TableId) GetSessionIdentifiers()
        {
            var guestId = HttpContext.Session.GetString(GuestIdKey);
            var tableId = HttpContext.Session.GetInt32(TableIdKey);
            return (guestId, tableId);
        }

        private List<CartItem> GetCartFromSession(string cartKey)
        {
            return HttpContext.Session.GetObjectFromJson<List<CartItem>>(cartKey) ?? new List<CartItem>();
        }
    }
}