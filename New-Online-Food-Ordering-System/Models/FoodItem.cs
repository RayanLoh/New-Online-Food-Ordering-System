using System.ComponentModel.DataAnnotations;

namespace New_Online_Food_Ordering_System.Models
{
    public class FoodItem
    {
        // 1. ID (主键)
        [Key]
        public int Id { get; set; }

        // 2. 食物名字 (必填)
        [Required(ErrorMessage = "Food Name?")]
        public required string Name { get; set; }

        // 3. 描述 (可以不填，所以加了个问号 ?)
        public string? Description { get; set; }

        // 4. 价格 (必填)
        [Required]
        [Range(0.01, 10000, ErrorMessage = "price cannot be negative or zero")]
        public decimal Price { get; set; }

        // 5. 分类 (比如：汉堡、饮料)
        public required string Category { get; set; }

        // 6. 图片链接
        public string? ImageUrl { get; set; }

        // 7. 是否有货 (默认给它 true，就是有货)
        public bool IsAvailable { get; set; } = true;

        // 8. 创建时间 (默认是当前时间)
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}