using System.Text.Json;

namespace Lap3girl.Extensions
{
    public static class SessionExtensions
    {
        // Hàm lưu dữ liệu vào Session
        public static void Set<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        // Hàm lấy dữ liệu từ Session ra
        public static T? Get<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}