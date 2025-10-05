using System.Text.Json.Serialization;

namespace ApiTestFramework.Models
{
    public class PostResponse
    {
        [JsonPropertyName("json")]
        public PostData? Json { get; set; }
        
        [JsonPropertyName("url")]
        public string? Url { get; set; }
        
        [JsonPropertyName("headers")]
        public Dictionary<string, string>? Headers { get; set; }
    }

    public class PostData
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        
        [JsonPropertyName("email")]
        public string? Email { get; set; }
    }

    public class HeadersResponse
    {
        [JsonPropertyName("headers")]
        public Dictionary<string, string>? Headers { get; set; }
    }

    public class StatusResponse
    {
        // httpbin просто возвращает пустое тело для status endpoints
        // мы будем проверять только статус код
    }
}