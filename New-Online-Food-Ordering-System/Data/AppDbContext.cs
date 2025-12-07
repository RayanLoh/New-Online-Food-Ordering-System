using Microsoft.EntityFrameworkCore;
using New_Online_Food_Ordering_System.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace New_Online_Food_Ordering_System.Data
{
    public class AppDbContext : DbContext
    {
        // 构造函数：将配置（如连接字符串）传递给基类
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // ==========================================
        // 1. 定义数据库表 (DbSet)
        // ==========================================

        // 对应 MenuItems 表 (代码里叫 FoodItem)
        public DbSet<FoodItem> MenuItems { get; set; }

        // 对应 Orders 表
        public DbSet<Order> Orders { get; set; }

        // 对应 OrderItems 表 (中间表)
        public DbSet<OrderItem> OrderItems { get; set; }

        // 对应 Tables 表 (餐厅桌号)
        public DbSet<Table> Tables { get; set; }


        // ==========================================
        // 2. 详细配置 (Fluent API)
        // ==========================================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- A. 配置表名 (可选，如果不写默认就是 DbSet 的名字) ---
            modelBuilder.Entity<FoodItem>().ToTable("MenuItems");
            modelBuilder.Entity<Order>().ToTable("Orders");
            modelBuilder.Entity<OrderItem>().ToTable("OrderItems");

            // --- B. 配置金额精度 (非常重要！) ---
            // SQL Server 对 decimal 需要指定精度，否则会报错或警告
            modelBuilder.Entity<FoodItem>()
                .Property(f => f.Price)
                .HasColumnType("decimal(18,2)"); // 18位数字，2位小数

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.Price)
                .HasColumnType("decimal(18,2)");

            // --- C. 配置关系 (Relationships) ---

            // 配置 OrderItem 与 Order 的关系 (一对多)
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade); // 如果删了订单，里面的菜也一起删掉

            // 配置 OrderItem 与 FoodItem 的关系 (一对多)
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.FoodItem)
                .WithMany() // FoodItem 不需要知道它被哪些订单点过，所以这里留空
                .HasForeignKey(oi => oi.FoodItemId)
                .OnDelete(DeleteBehavior.Restrict); // 删了菜单里的菜，不能把历史订单删了（防止数据丢失）

            // --- D. 种子数据 (Seed Data) ---
            // 当数据库创建时，自动塞入一些初始数据，不用手动一条条加
            modelBuilder.Entity<FoodItem>().HasData(
                new FoodItem { Id = 1, Name = "Neon Burger", Price = 15.99m, Description = "Cyberpunk style burger", ImageUrl = "https://images.unsplash.com/photo-1568901346375-23c9450c58cd", IsAvailable = true, Category = "Main" },
                new FoodItem { Id = 2, Name = "Quantum Pizza", Price = 22.50m, Description = "Pizza with multiple states", ImageUrl = "https://images.unsplash.com/photo-1513104890138-7c749659a591", IsAvailable = true, Category = "Main" }
            );
        }
    }
}