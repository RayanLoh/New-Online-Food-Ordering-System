using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

public class CartController : Controller
{
    // 模拟数据库/Session中的购物车
    // 在真实 AWS 环境中，你会在这里调用 DynamoDB SDK
    private static List<CartItem> _cart = new List<CartItem>();

    [HttpPost]
    public IActionResult AddToCart([FromBody] CartItem item)
    {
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

        // 返回最新的数量给前端，更新徽章
        return Json(new { success = true, totalItems = _cart.Sum(x => x.Quantity) });
    }

    [HttpGet]
    public IActionResult GetCartCount()
    {
        return Json(new { count = _cart.Sum(x => x.Quantity) });
    }

    public IActionResult Index()
    {
        // 直接返回购物车页面视图，数据由 C# 传递
        return View(_cart);
    }
}

public class CartItem
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Image { get; set; }
    public int Quantity { get; set; }
}