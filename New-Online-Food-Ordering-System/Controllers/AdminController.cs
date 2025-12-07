using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    item.ImageUrl = await SaveImage(imageFile);
                }
                else
                {
                    item.ImageUrl = "https://placehold.co/400x300?text=No+Image";
                }

                item.CreatedAt = DateTime.UtcNow;
                _context.MenuItems.Add(item);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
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

        // 4. [D]elete: 删除 (为了简单，直接用 POST)
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.MenuItems.FindAsync(id);
            if (item != null)
            {
                _context.MenuItems.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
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