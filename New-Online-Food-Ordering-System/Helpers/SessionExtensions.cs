//using Microsoft.AspNetCore.Http;
//using Newtonsoft.Json; // 如果报错，需安装 Newtonsoft.Json NuGet 包，或者用 System.Text.Json

//namespace New_Online_Food_Ordering_System.Helpers
//{
//    public static class SessionExtensions
//    {
//        public static void SetObjectAsJson(this ISession session, string key, object value)
//        {
//            session.SetString(key, JsonConvert.SerializeObject(value));
//        }

//        public static T GetObjectFromJson<T>(this ISession session, string key)
//        {
//            var value = session.GetString(key);
//            return value == null ? default(T) : JsonConvert.DeserializeObject<T>(value);
//        }
//    }
//}