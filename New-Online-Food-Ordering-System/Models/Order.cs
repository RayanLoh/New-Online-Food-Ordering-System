using System.ComponentModel.DataAnnotations;

namespace New_Online_Food_Ordering_System.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public int TableId { get; set; }

        public Table? Table { get; set; }

        // --- 餐厅堂食的核心 ---
        [Required]
        public string? TableName { get; set; } // 例如："Table 1", "VIP Room 2"

        // 订单总金额
        public decimal TotalPrice { get; set; }

        // 订单时间
        public DateTime OrderTime { get; set; } = DateTime.Now;

        // 订单状态: "Pending"(待处理), "Cooking"(烹饪中), "Served"(已上菜), "Paid"(已付款)
        public string Status { get; set; } = "Pending";

        // --- 关系 (Relationship) ---
        // 一个订单包含“很多”具体的菜
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}