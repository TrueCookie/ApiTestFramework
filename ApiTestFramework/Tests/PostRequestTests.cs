using NUnit.Framework;
using FluentAssertions;
using ApiTestFramework.Clients;
using System.Net;

namespace ApiTestFramework.Tests
{
    [TestFixture]
    [Category("Functional")]
    public class PostRequestTests
    {
        private HttpBinClient _client = null!;

        [SetUp]
        public void Setup()
        {
            _client = new HttpBinClient();
        }

        [Test]
        [Description("POST запрос с валидными данными возвращает 200")]
        public async Task PostData_ValidData_ReturnsSuccess()
        {
            // Arrange
            var testData = new
            {
                name = "Test User",
                email = "test@example.com"
            };

            // Act
            var response = await _client.PostData(testData);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.IsSuccessful.Should().BeTrue();
        }

        [Test]
        [Description("POST запрос возвращает отправленные данные")]
        public async Task PostData_ValidData_EchoesBackData()
        {
            // Arrange
            var testData = new
            {
                name = "John Doe",
                email = "john@test.com"
            };

            // Act
            var response = await _client.PostData(testData);

            // Assert
            response.Data.Should().NotBeNull();
            response.Data!.Json.Should().NotBeNull();
            response.Data.Json!.Name.Should().Be("John Doe");
            response.Data.Json.Email.Should().Be("john@test.com");
        }

        [Test]
        [Description("POST запрос с пустым объектом")]
        public async Task PostData_EmptyObject_ReturnsSuccess()
        {
            // Arrange
            var emptyData = new { };

            // Act
            var response = await _client.PostData(emptyData);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.Data.Should().NotBeNull();
        }

        [Test]
        [Description("POST запрос возвращает корректный URL")]
        public async Task PostData_ValidData_ReturnsCorrectUrl()
        {
            // Arrange
            var testData = new { test = "data" };

            // Act
            var response = await _client.PostData(testData);

            // Assert
            response.Data.Should().NotBeNull();
            response.Data!.Url.Should().Contain("/post");
        }

        [Test]
        [Description("POST запрос с кириллицей")]
        public async Task PostData_CyrillicData_HandlesCorrectly()
        {
            // Arrange
            var cyrillicData = new
            {
                name = "Иван Иванов",
                city = "Москва"
            };

            // Act
            var response = await _client.PostData(cyrillicData);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.Data.Should().NotBeNull();
            response.Data!.Json.Should().NotBeNull();
        }

        [Test]
        [Description("POST запрос с большим объёмом данных")]
        public async Task PostData_LargePayload_HandlesCorrectly()
        {
            // Arrange
            var largeData = new
            {
                description = new string('A', 1000), // 1000 символов
                items = Enumerable.Range(1, 100).Select(i => new { id = i, name = $"Item {i}" })
            };

            // Act
            var response = await _client.PostData(largeData);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.Data.Should().NotBeNull();
        }

        [TestCase("special@chars!.com")]
        [TestCase("user+tag@domain.co.uk")]
        [TestCase("123@456.789")]
        [Description("POST с различными форматами email")]
        public async Task PostData_VariousEmailFormats_AcceptsAll(string email)
        {
            // Arrange
            var testData = new
            {
                name = "Test",
                email = email
            };

            // Act
            var response = await _client.PostData(testData);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.Data!.Json!.Email.Should().Be(email);
        }
    }
}