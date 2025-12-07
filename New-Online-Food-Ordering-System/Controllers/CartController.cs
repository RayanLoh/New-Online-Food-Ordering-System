using Microsoft.AspNetCore.Mvc;
using New_Online_Food_Ordering_System.Models;
using System.Collections.Generic;
using System.Linq;

namespace New_Online_Food_Ordering_System.Controllers
{
    public class CartController : Controller
    {
        // 模拟数据库/Session中的购物车
        private static List<CartItem> _cart = new List<CartItem>();

        [HttpPost]
        public IActionResult AddToCart([FromBody] CartItem item)
        {
            if (item == null) return Json(new { success = false, message = "Item is empty" });

            var existing = _cart.FirstOrDefault(x => x.Id == item.Id);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                item.Quantity = 1;
                _cart.Add(item);
            }

            return Json(new { success = true, totalItems = _cart.Sum(x => x.Quantity) });
        }

        [HttpGet]
        public IActionResult GetCartCount()
        {
            return Json(new { count = _cart.Sum(x => x.Quantity) });
        }

        [HttpPost]
        public IActionResult UpdateQuantity([FromBody] UpdateQtyReq req)
        {
            var item = _cart.FirstOrDefault(x => x.Id == req.Id);
            if (item != null)
            {
                item.Quantity += req.Change;
                if (item.Quantity <= 0) _cart.Remove(item);
            }
            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult RemoveItem(int id)
        {
            var item = _cart.FirstOrDefault(x => x.Id == id);
            if (item != null) _cart.Remove(item);
            return Json(new { success = true });
        }

        public IActionResult Index()
        {
            // 3. 确保绝对不传 null
            return View(_cart ?? new List<CartItem>());
        }
    }

    // 用于接收更新数量的参数的小类
    public class UpdateQtyReq
    {
        public int Id { get; set; }
        public int Change { get; set; }
    }
}