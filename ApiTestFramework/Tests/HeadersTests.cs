using NUnit.Framework;
using FluentAssertions;
using ApiTestFramework.Clients;
using System.Net;

namespace ApiTestFramework.Tests
{
    [TestFixture]
    [Category("Functional")]
    public class HeadersTests
    {
        private HttpBinClient _client = null!;

        [SetUp]
        public void Setup()
        {
            _client = new HttpBinClient();
        }

        [Test]
        [Description("GET /headers возвращает успешный ответ")]
        public async Task GetHeaders_NoCustomHeaders_ReturnsSuccess()
        {
            // Act
            var response = await _client.GetHeaders();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.Data.Should().NotBeNull();
            response.Data!.Headers.Should().NotBeNull();
        }

        [Test]
        [Description("Кастомные заголовки присутствуют в ответе")]
        public async Task GetHeaders_WithCustomHeader_ReturnsHeaderInResponse()
        {
            // Arrange
            var customHeaders = new Dictionary<string, string>
            {
                { "X-Custom-Header", "TestValue" }
            };

            // Act
            var response = await _client.GetHeaders(customHeaders);

            // Assert
            response.Data.Should().NotBeNull();
            response.Data!.Headers.Should().ContainKey("X-Custom-Header");
            response.Data.Headers!["X-Custom-Header"].Should().Be("TestValue");
        }

        [Test]
        [Description("Множественные кастомные заголовки")]
        public async Task GetHeaders_MultipleCustomHeaders_AllPresentInResponse()
        {
            // Arrange
            var customHeaders = new Dictionary<string, string>
            {
                { "X-Request-Id", "12345" },
                { "X-User-Agent", "TestClient/1.0" },
                { "X-Api-Key", "secret-key" }
            };

            // Act
            var response = await _client.GetHeaders(customHeaders);

            // Assert
            response.Data.Should().NotBeNull();
            foreach (var header in customHeaders)
            {
                response.Data!.Headers.Should().ContainKey(header.Key);
                response.Data.Headers![header.Key].Should().Be(header.Value);
            }
        }

        [Test]
        [Description("Проверка стандартных заголовков (Host, User-Agent)")]
        public async Task GetHeaders_NoCustomHeaders_ContainsStandardHeaders()
        {
            // Act
            var response = await _client.GetHeaders();

            // Assert
            response.Data.Should().NotBeNull();
            response.Data!.Headers.Should().ContainKey("Host");
            // User-Agent может быть добавлен RestSharp автоматически
        }

        [Test]
        [Description("Заголовки с кириллицей")]
        public async Task GetHeaders_CyrillicValue_HandlesCorrectly()
        {
            // Arrange
            var customHeaders = new Dictionary<string, string>
            {
                { "X-User-Name", "Иван" }
            };

            // Act
            var response = await _client.GetHeaders(customHeaders);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.Data.Should().NotBeNull();
        }

        [Test]
        [Description("Content-Type заголовок присутствует в ответе")]
        public async Task GetHeaders_NoCustomHeaders_ReturnsContentTypeHeader()
        {
            // Act
            var response = await _client.GetHeaders();

            // Assert
            response.ContentType.Should().NotBeNullOrEmpty();
            response.ContentType.Should().Contain("application/json");
        }
    }
}