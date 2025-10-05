using NUnit.Framework;
using FluentAssertions;
using ApiTestFramework.Clients;
using System.Net;

namespace ApiTestFramework.Tests
{
    [TestFixture]
    [Category("Functional")]
    public class StatusCodeTests
    {
        private HttpBinClient _client = null!;

        [SetUp]
        public void Setup()
        {
            _client = new HttpBinClient();
        }

        [Test]
        [Description("Проверка успешного ответа 200 OK")]
        public async Task GetStatus_200_ReturnsSuccess()
        {
            // Act
            var response = await _client.GetStatus(200);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.IsSuccessful.Should().BeTrue();
        }

        [Test]
        [Description("Проверка редиректа 301")]
        public async Task GetStatus_301_ReturnsMovedPermanently()
        {
            // Act
            var response = await _client.GetStatus(301);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.MovedPermanently);
        }

        [Test]
        [Description("Проверка ошибки клиента 404")]
        public async Task GetStatus_404_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetStatus(404);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
            response.IsSuccessful.Should().BeFalse();
        }

        [Test]
        [Description("Проверка ошибки сервера 500")]
        public async Task GetStatus_500_ReturnsInternalServerError()
        {
            // Act
            var response = await _client.GetStatus(500);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        }

        [TestCase(200, HttpStatusCode.OK)]
        [TestCase(201, HttpStatusCode.Created)]
        [TestCase(204, HttpStatusCode.NoContent)]
        [TestCase(400, HttpStatusCode.BadRequest)]
        [TestCase(401, HttpStatusCode.Unauthorized)]
        [TestCase(403, HttpStatusCode.Forbidden)]
        [TestCase(503, HttpStatusCode.ServiceUnavailable)]
        [Description("Параметризованный тест для множественных статус кодов")]
        public async Task GetStatus_VariousCodes_ReturnsExpectedStatusCode(
            int requestedCode, 
            HttpStatusCode expectedStatus)
        {
            // Act
            var response = await _client.GetStatus(requestedCode);

            // Assert
            response.StatusCode.Should().Be(expectedStatus);
        }

        [Test]
        [Description("Проверка времени ответа")]
        public async Task GetStatus_200_ResponseTimeIsAcceptable()
        {
            // Arrange
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            
            // Act
            var response = await _client.GetStatus(200);
            stopwatch.Stop();

            // Assert
            stopwatch.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(2), 
                "API должен отвечать быстро");
        }
    }
}