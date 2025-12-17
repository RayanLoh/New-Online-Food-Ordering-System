using System.ComponentModel.DataAnnotations;

namespace New_Online_Food_Ordering_System.Models
{
    public class Table
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string? Name { get; set; } // "No.1", "No.2", "Outdoor A"

        // 这张桌子能坐几个人？
        public int Capacity { get; set; }

        // 桌子状态：有空位
        public int? CurrentOrderId { get; set; }
        public Order? CurrentOrder { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}