using Microsoft.Extensions.Configuration;

namespace ApiTestFramework.Configuration
{
    public class TestSettings
    {
        private static TestSettings? _instance;
        private readonly IConfiguration _configuration;

        private TestSettings()
        {
            _configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();
        }

        public static TestSettings Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new TestSettings();
                }
                return _instance;
            }
        }

        public string BaseUrl => _configuration["ApiSettings:BaseUrl"] 
            ?? throw new InvalidOperationException("BaseUrl не настроен");
        
        public int Timeout => int.Parse(_configuration["ApiSettings:Timeout"] ?? "30");
        
        public int RetryCount => int.Parse(_configuration["ApiSettings:RetryCount"] ?? "3");
    }
}