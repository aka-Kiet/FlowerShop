using System.Text.Json;

namespace EF_Project03.Helpers
{
    public static class StringExtensions
    {
        public static string? GetFirstImage(this string? json)
        {
            if (string.IsNullOrEmpty(json)) return null;
            try
            {
                return JsonSerializer.Deserialize<List<string>>(json)?.FirstOrDefault();
            }
            catch { return null; }
        }
    }
}
