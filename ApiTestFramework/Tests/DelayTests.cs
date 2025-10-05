using NUnit.Framework;
using FluentAssertions;
using ApiTestFramework.Clients;
using System.Net;
using System.Diagnostics;

namespace ApiTestFramework.Tests
{
    [TestFixture]
    [Category("Functional")]
    public class DelayTests
    {
        private HttpBinClient _client = null!;

        [SetUp]
        public void Setup()
        {
            _client = new HttpBinClient();
        }

        [Test]
        [Description("Задержка 2 секунды работает корректно")]
        public async Task GetDelay_2Seconds_ReturnsAfterDelay()
        {
            // Arrange
            var expectedDelay = 2;
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _client.GetDelay(expectedDelay);
            stopwatch.Stop();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            stopwatch.Elapsed.TotalSeconds.Should().BeGreaterThanOrEqualTo(expectedDelay - 0.5); // Допуск
            stopwatch.Elapsed.TotalSeconds.Should().BeLessThan(expectedDelay + 1); // Не слишком долго
        }

        [Test]
        [Description("Минимальная задержка (1 секунда)")]
        public async Task GetDelay_1Second_ReturnsSuccess()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _client.GetDelay(1);
            stopwatch.Stop();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            stopwatch.Elapsed.TotalSeconds.Should().BeGreaterThanOrEqualTo(0.9);
        }

        [Test]
        [Description("Задержка 5 секунд")]
        public async Task GetDelay_5Seconds_HandlesLongerDelay()
        {
            // Arrange
            var expectedDelay = 5;
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _client.GetDelay(expectedDelay);
            stopwatch.Stop();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            stopwatch.Elapsed.TotalSeconds.Should().BeGreaterThanOrEqualTo(expectedDelay - 0.5);
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [Description("Параметризованный тест задержек")]
        public async Task GetDelay_VariousDelays_RespectsDelayParameter(int delaySeconds)
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _client.GetDelay(delaySeconds);
            stopwatch.Stop();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            stopwatch.Elapsed.TotalSeconds.Should().BeGreaterThanOrEqualTo(delaySeconds - 0.5,
                $"Задержка должна быть не менее {delaySeconds} секунд");
        }

        [Test]
        [Description("Проверка времени выполнения запроса")]
        public async Task GetDelay_2Seconds_ResponseTimeIsRecorded()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();
            
            // Act
            var response = await _client.GetDelay(2);
            stopwatch.Stop();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            stopwatch.Elapsed.TotalSeconds.Should().BeGreaterThan(1.5);
        }

        [Test]
        [Ignore("Этот тест долгий, запускать вручную")]
        [Description("Очень долгая задержка (10 секунд)")]
        public async Task GetDelay_10Seconds_HandlesVeryLongDelay()
        {
            // Arrange
            var stopwatch = Stopwatch.StartNew();

            // Act
            var response = await _client.GetDelay(10);
            stopwatch.Stop();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            stopwatch.Elapsed.TotalSeconds.Should().BeGreaterThanOrEqualTo(9.5);
        }
    }
}