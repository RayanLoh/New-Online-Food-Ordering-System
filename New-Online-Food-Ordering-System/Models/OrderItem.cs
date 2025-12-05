using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace New_Online_Food_Ordering_System.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        // --- 属于哪个订单？ ---
        public int OrderId { get; set; }
        // 这是一个导航属性，方便代码里直接访问 Order 对象
        [ForeignKey("OrderId")]
        public virtual Order? Order { get; set; }

        // --- 点了哪个菜？ ---
        public int FoodItemId { get; set; }
        [ForeignKey("FoodItemId")]
        public virtual FoodItem? FoodItem { get; set; }

        // --- 点了多少份？ ---
        public int Quantity { get; set; }

        // --- 这一份当时的价格是多少？ ---
        // (这是个好习惯：万一以后菜单涨价了，历史订单的价格不应该变)
        public decimal Price { get; set; }
    }
}