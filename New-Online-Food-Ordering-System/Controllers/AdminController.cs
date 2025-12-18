using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using New_Online_Food_Ordering_System.Data;
using New_Online_Food_Ordering_System.Models;

namespace New_Online_Food_Ordering_System.Controllers
{
    [Authorize(Roles = "Admin")] // 🔒 只有 Admin 能进
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // 1. [R]ead: 仪表盘，显示所有菜品
        public IActionResult Index()
        {
            var items = _context.MenuItems.ToList();
            return View(items);
        }

        // 2. [C]reate: 显示创建表单
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // [C]reate: 处理提交
        [HttpPost]
        public async Task<IActionResult> Create(FoodItem item, IFormFile? imageFile)
        {
            // 1. 确保在验证模型前，设置所有不在表单中的 [Required] 字段
            // 假设 FoodItem 模型中 CreatedAt 是必须的
            item.CreatedAt = DateTime.UtcNow; // 必须放在 ModelState.IsValid 检查之前

            if (ModelState.IsValid)
            {
                // 2. 处理图片上传
                if (imageFile != null)
                {
                    // SaveImage 负责将图片保存到 wwwroot 并返回 URL
                    item.ImageUrl = await SaveImage(imageFile);
                }
                else
                {
                    // 如果没有上传图片，使用默认的占位图
                    item.ImageUrl = "https://placehold.co/400x300?text=No+Image";
                }

                // 3. 写入数据库
                _context.MenuItems.Add(item);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // 4. 如果 ModelState.IsValid == false，返回视图并显示错误
            // 这样用户才能看到是哪个字段验证失败了
            return View(item);
        }

        // 3. [U]pdate: 显示编辑表单
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _context.MenuItems.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // [U]pdate: 处理修改提交
        [HttpPost]
        public async Task<IActionResult> Edit(int id, FoodItem item, IFormFile? imageFile)
        {
            if (id != item.Id) return NotFound();

            if (ModelState.IsValid)
            {
                // 如果用户上传了新图片，就保存新的；否则保留旧的
                if (imageFile != null)
                {
                    item.ImageUrl = await SaveImage(imageFile);
                }

                // 告诉 EF Core 这个对象被修改了
                _context.Update(item);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }

        // 4. [D]elete: 实际上是禁用/下架
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.MenuItems.FindAsync(id);
            if (item != null)
            {
                // 逻辑修改：不再移除，而是把可用状态设为 false
                item.IsAvailable = false;

                _context.MenuItems.Update(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 🍔 以下是 Table (桌子) 管理的 CRUD 
        // ===========================================

        // 5. [R]ead: 显示所有桌子及其状态
        // 路由将是 /Admin/Tables
        public async Task<IActionResult> Tables()
        {
            // 加载所有桌子，并包含它们当前的活动订单 (CurrentOrder)
            var tables = await _context.Tables
                                       .Include(t => t.CurrentOrder) // 包含当前订单，以便知道桌子是否被占用
                                       .ToListAsync();
            return View(tables);
        }

        // 6. [C]reate: 显示创建桌子的表单
        [HttpGet]
        public IActionResult CreateTable()
        {
            return View(); // Views/Admin/CreateTable.cshtml
        }

        // [C]reate: 处理提交
        // 只需要 Name 和 Capacity
        [HttpPost]
        public async Task<IActionResult> CreateTable(Table table)
        {
            // 简化逻辑：只允许管理员输入 Name 和 Capacity
            if (ModelState.IsValid)
            {
                // 确保只有这三项被设置
                var newTable = new Table
                {
                    Name = table.Name,
                    Capacity = table.Capacity
                    // CurrentOrderId 和 QrCodeUrl 留空/默认
                };

                _context.Tables.Add(newTable);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Tables));
            }
            return View(table);
        }

        // 7. [U]pdate: 显示编辑桌子的表单
        [HttpGet]
        public async Task<IActionResult> EditTable(int id)
        {
            var table = await _context.Tables.FindAsync(id);
            if (table == null) return NotFound();
            return View(table);
        }

        // [U]pdate: 处理修改提交
        [HttpPost]
        public async Task<IActionResult> EditTable(int id, Table table)
        {
            if (id != table.Id) return NotFound();

            // 只需要更新 Name 和 Capacity
            var tableToUpdate = await _context.Tables.FindAsync(id);
            if (tableToUpdate == null) return NotFound();

            if (ModelState.IsValid)
            {
                tableToUpdate.Name = table.Name;
                tableToUpdate.Capacity = table.Capacity;
                // 注意：我们不让管理员手动修改 CurrentOrderId 或 IsAvailable，它们由订单逻辑驱动。

                _context.Update(tableToUpdate);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Tables));
            }
            return View(table);
        }

        // 8. [D]elete: 删除桌子
        [HttpPost]
        public async Task<IActionResult> DeleteTable(int id)
        {
            var table = await _context.Tables.FindAsync(id);
            if (table != null)
            {
                // 🚨 警告：如果该桌子有关联的 CurrentOrderId，删除会失败 (由数据库的 Restrict 约束保护)
                _context.Tables.Remove(table);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Tables));
        }

        // 辅助函数：保存图片到 wwwroot/images/menu
        private async Task<string> SaveImage(IFormFile imageFile)
        {
            string wwwRootPath = _webHostEnvironment.WebRootPath;
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            string uploadPath = Path.Combine(wwwRootPath, "images", "menu");

            if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

            using (var fileStream = new FileStream(Path.Combine(uploadPath, fileName), FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            return "/images/menu/" + fileName;
        }
    }
}