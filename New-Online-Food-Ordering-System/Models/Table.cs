using System.ComponentModel.DataAnnotations;

namespace New_Online_Food_Ordering_System.Models
{
    public class Table
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } // "No.1", "No.2", "Outdoor A"

        // 这张桌子能坐几个人？
        public int Capacity { get; set; }

        // 桌子状态：true = 有空位，false = 满座
        public bool IsAvailable { get; set; } = true;

        // 这是一个专门给这张桌子的 URL 或 Token，用来生成二维码
        // 顾客扫这桌的码，系统自动知道是 "Table 1"
        public string? QrCodeUrl { get; set; }
    }
}