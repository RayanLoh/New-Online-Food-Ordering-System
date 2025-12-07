using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using New_Online_Food_Ordering_System.Models;
using System.Security.Claims;

namespace New_Online_Food_Ordering_System.Controllers
{
    public class AccountController : Controller
    {
        // 处理登录请求 (POST)
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            if (!ModelState.IsValid) return Json(new { success = false, message = "Invalid input." });

            // =============================================
            // 🔒 逻辑 1：Admin 登录 (硬编码检查)
            // =============================================
            if (model.Email.ToLower() == "admin" && model.Password == "admin")
            {
                // 发给浏览器一张 "Admin" 身份证
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, "Administrator"),
                    new Claim(ClaimTypes.Role, "Admin") // 🔥 关键：有了这个才能进 AdminController
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                // 告诉前端跳去后台
                return Json(new { success = true, redirectUrl = "/Admin/Index" });
            }

            // =============================================
            // 👤 逻辑 2：普通用户登录 (硬编码模拟)
            // =============================================
            if (model.Password == "password123")
            {
                // 发给浏览器一张 "Customer" 身份证
                // 我们直接用他输入的 Email 作为名字
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, model.Email),
                    new Claim(ClaimTypes.Role, "Customer")
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                // 告诉前端跳去首页
                return Json(new { success = true, redirectUrl = "/Home/Index" });
            }

            return Json(new { success = false, message = "Invalid email or password." });
        }

        // 处理登出
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            // 1. 清除服务器端的 Cookie (身份证作废)
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // 2. 直接跳转回首页
            return RedirectToAction("Index", "Home");
        }
    }
}