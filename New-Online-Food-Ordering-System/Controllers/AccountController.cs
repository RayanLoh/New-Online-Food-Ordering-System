using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using New_Online_Food_Ordering_System.Models;
using System.Security.Claims;

namespace New_Online_Food_Ordering_System.Controllers
{
    public class AccountController : Controller
    {
        // 1. 显示 "我的账户" 页面
        // [Authorize] 属性表示：只有登录了才能进，没登录会自动跳去登录页
        [Authorize]
        public IActionResult Index()
        {
            // 从 Cookie 中读取当前用户的名字/邮箱
            var userEmail = User.Identity?.Name ?? "User";
            ViewData["UserEmail"] = userEmail;

            return View(); // 对应 Views/Account/Index.cshtml
        }

        // 2. 处理登录请求 (POST)
        // 配合前端 fetch('/Account/Login', ...) 使用
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid input." });
            }

            // --- 模拟数据库验证 (以后这里换成 AWS DynamoDB/Cognito) ---
            // 假设只要密码是 "password123" 就让过
            bool isValidUser = (model.Password == "password123");

            if (isValidUser)
            {
                // A. 创建用户的“身份证” (Claims)
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, model.Email),
                    new Claim(ClaimTypes.Role, "Customer"),
                    new Claim("UserId", "1001") // 模拟 ID
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true, // 记住我 (Keep me logged in)
                    ExpiresUtc = DateTime.UtcNow.AddDays(7)
                };

                // B. 发给浏览器加密的 Cookie
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                return Json(new { success = true, message = "Login successful!" });
            }

            return Json(new { success = false, message = "Invalid email or password." });
        }

        // 3. 处理登出 (Logout)
        [HttpPost] // 为了安全，登出最好用 POST
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Json(new { success = true, message = "Logged out successfully." });
        }

        // 4. 处理注册 (Register)
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Validation failed." });
            }

            // --- 模拟保存到数据库 ---
            // 以后在这里写 DynamoDB PutItem 代码

            // 注册成功后，通常直接帮用户登录
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, model.Email),
                new Claim(ClaimTypes.Role, "Customer")
            };
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            return Json(new { success = true, message = "Account created!" });
        }

        // 5. Google 登录跳转 (后端生成 URL)
        [HttpGet]
        public IActionResult GoogleLogin()
        {
            // 这里放你 Google Cloud 的配置
            string clientId = "YOUR_GOOGLE_CLIENT_ID";
            string redirectUri = "http://localhost:5000/Account/GoogleCallback"; // 注意端口号要对
            string scope = "profile email";

            string googleUrl = $"https://accounts.google.com/o/oauth2/v2/auth?client_id={clientId}&redirect_uri={redirectUri}&response_type=code&scope={scope}";

            return Redirect(googleUrl);
        }

        // 6. Google 回调处理
        [HttpGet]
        public async Task<IActionResult> GoogleCallback(string code)
        {
            if (string.IsNullOrEmpty(code)) return RedirectToAction("Index", "Home");

            // 以后：在这里用 C# 代码拿 code 去换 Access Token (服务器端通信，更安全)
            // 现在：先简单模拟登录成功

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, "GoogleUser"), // 暂时写死
                new Claim(ClaimTypes.AuthenticationMethod, "Google")
            };
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            // 登录成功，跳回首页或账户页
            return RedirectToAction("Index", "Account");
        }
    }
}