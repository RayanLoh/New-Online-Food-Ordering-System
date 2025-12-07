using System.ComponentModel.DataAnnotations;

namespace New_Online_Food_Ordering_System.Models
{
    // 这是一个纯 C# 类，不对应数据库表
    public class LoginViewModel
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}