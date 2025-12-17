using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using New_Online_Food_Ordering_System.Models;
using New_Online_Food_Ordering_System.Data; // 引用你的 Data 命名空间

var builder = WebApplication.CreateBuilder(args);

//builder.WebHost.UseKestrel(serverOptions => { serverOptions.ListenAnyIP(5000); });

// ==========================================
// 🟢 1. 添加服务 (Add Services)
// ==========================================

// 添加 MVC 控制器和视图服务
builder.Services.AddControllersWithViews();

// 添加 Session 服务 (用于存储桌号 TableId)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.IdleTimeout = TimeSpan.FromMinutes(30); // 30分钟如果不动，Session失效
    options.Cookie.HttpOnly = true; // 增强安全性，JS无法读取
    options.Cookie.IsEssential = true; // 必须的 Cookie
});

// 添加 Authentication (认证) 服务 - 使用 Cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Home/Index"; // 如果没登录试图访问受保护页面，跳回首页
        options.ExpireTimeSpan = TimeSpan.FromDays(7); // Cookie 存活7天
    });

// 添加数据库上下文 (AppDbContext)
// 注意：如果你还没有配置 appsettings.json 里的 ConnectionStrings，这行可能会报错
// 这里的 "DefaultConnection" 要和 appsettings.json 里的一致
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ==========================================
// ⛔️ 警戒线：构建应用
// ==========================================
var app = builder.Build();

// ==========================================
// 🟡 2. 配置 HTTP 管道 (Middleware Pipeline)
// ==========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // 允许访问 wwwroot 下的 css/js/图片

app.UseRouting();

app.UseSession();

// 中间件顺序非常重要：
// 1. 先认证 (Authentication): 检查 "你是谁" (读 Cookie)
app.UseAuthentication();

// 2. 再授权 (Authorization): 检查 "你能干什么" (角色权限)
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"); // 默认路由：Home -> Index

app.Run();