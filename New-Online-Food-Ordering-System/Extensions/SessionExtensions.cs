using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace New_Online_Food_Ordering_System.Extensions
{
    // 这个类用于扩展 ASP.NET Core 的 ISession 接口
    public static class SessionExtensions
    {
        // 将对象序列化为 JSON 字符串并存储到 Session
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            // 确保只存储非空对象
            if (value != null)
            {
                session.SetString(key, JsonSerializer.Serialize(value));
            }
        }

        // 从 Session 读取 JSON 字符串，并反序列化为 T 类型对象
        public static T? GetObjectFromJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            // 如果 Session 中没有值，返回 T 类型的默认值 (对于 List 就是 null)
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}