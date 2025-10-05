using RestSharp;
using ApiTestFramework.Configuration;
using ApiTestFramework.Models;
using System.Net;

namespace ApiTestFramework.Clients
{
    public class HttpBinClient
    {
        private readonly RestClient _client;
        private readonly TestSettings _settings;

        public HttpBinClient()
        {
            _settings = TestSettings.Instance;
            
            var options = new RestClientOptions(_settings.BaseUrl)
            {
                Timeout = TimeSpan.FromSeconds(_settings.Timeout),
                ThrowOnAnyError = false, // Мы сами будем обрабатывать ошибки
                FollowRedirects = false
            };
            
            _client = new RestClient(options);
        }

        /// <summary>
        /// Проверка статус кода
        /// GET /status/{code}
        /// </summary>
        public async Task<RestResponse> GetStatus(int statusCode)
        {
            var request = new RestRequest($"/status/{statusCode}");
            LogRequest("GET", $"/status/{statusCode}");
            
            var response = await _client.ExecuteAsync(request);
            LogResponse(response);
            
            return response;
        }

        /// <summary>
        /// Отправка POST запроса
        /// POST /post
        /// </summary>
        public async Task<RestResponse<PostResponse>> PostData(object data)
        {
            var request = new RestRequest("/post", Method.Post);
            request.AddJsonBody(data);
            
            LogRequest("POST", "/post", data);
            
            var response = await _client.ExecuteAsync<PostResponse>(request);
            LogResponse(response);
            
            return response;
        }

        /// <summary>
        /// Проверка задержки
        /// GET /delay/{seconds}
        /// </summary>
        public async Task<RestResponse> GetDelay(int seconds)
        {
            var request = new RestRequest($"/delay/{seconds}");
            LogRequest("GET", $"/delay/{seconds}");
            
            var startTime = DateTime.Now;
            var response = await _client.ExecuteAsync(request);
            var duration = DateTime.Now - startTime;
            
            LogResponse(response);
            Console.WriteLine($"[TIMING] Запрос выполнен за: {duration.TotalSeconds:F2}s");
            
            return response;
        }

        /// <summary>
        /// Получение заголовков
        /// GET /headers
        /// </summary>
        public async Task<RestResponse<HeadersResponse>> GetHeaders(Dictionary<string, string>? customHeaders = null)
        {
            var request = new RestRequest("/headers");
            
            if (customHeaders != null)
            {
                foreach (var header in customHeaders)
                {
                    request.AddHeader(header.Key, header.Value);
                }
            }
            
            LogRequest("GET", "/headers", customHeaders);
            
            var response = await _client.ExecuteAsync<HeadersResponse>(request);
            LogResponse(response);
            
            return response;
        }

        /// <summary>
        /// Retry механизм для нестабильных запросов
        /// </summary>
        public async Task<RestResponse<T>> ExecuteWithRetry<T>(RestRequest request, int maxRetries = 3)
        {
            RestResponse<T>? response = null;
            
            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                Console.WriteLine($"[RETRY] Попытка {attempt}/{maxRetries}");
                response = await _client.ExecuteAsync<T>(request);
                
                if (response.IsSuccessful)
                {
                    return response;
                }
                
                if (attempt < maxRetries)
                {
                    var delay = TimeSpan.FromSeconds(Math.Pow(2, attempt)); // Exponential backoff
                    Console.WriteLine($"[RETRY] Ожидание {delay.TotalSeconds}s перед следующей попыткой...");
                    await Task.Delay(delay);
                }
            }
            
            return response!;
        }

        // Вспомогательные методы для логирования
        private void LogRequest(string method, string endpoint, object? body = null)
        {
            Console.WriteLine($"\n[REQUEST] {method} {_settings.BaseUrl}{endpoint}");
            if (body != null)
            {
                Console.WriteLine($"[BODY] {System.Text.Json.JsonSerializer.Serialize(body)}");
            }
        }

        private void LogResponse(RestResponseBase response)
        {
            Console.WriteLine($"[RESPONSE] Status: {(int)response.StatusCode} {response.StatusCode}");
            
            if (!string.IsNullOrEmpty(response.Content))
            {
                var content = response.Content.Length > 200 
                    ? response.Content.Substring(0, 200) + "..." 
                    : response.Content;
                Console.WriteLine($"[RESPONSE] Body: {content}");
            }
        }
    }
}