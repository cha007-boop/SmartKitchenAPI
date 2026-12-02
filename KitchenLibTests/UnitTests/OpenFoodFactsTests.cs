using KitchenLib.Models;
using KitchenLib.Services;
using System.Net;
using System.Reflection;
using System.Diagnostics;

namespace KitchenLibTests.UnitTests
{
    [TestClass]
    [DoNotParallelize]
    public sealed class OpenFoodFactsTests
    {
        [TestMethod]
        public async Task GetByBarcodeAsync_ReturnsMappedProductAndRequestsBarcodeJson()
        {
            string json = """
                {
                    "product": {
                        "_keywords": ["milk", "whole milk"],
                        "categories_tags": ["en:dairy-products", "en:milk"],
                        "product_name_en": "Whole Milk",
                        "brands": "Example Brand"
                    }
                }
                """;

            var handler = new RecordingHttpMessageHandler(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(json)
            });
            var service = CreateService(handler);

            ProductInfo result = await service.GetByBarcodeAsync("123456789");

            Assert.AreEqual("Whole Milk", result.Name);
            Assert.AreEqual("Example Brand", result.Brand);
            Assert.AreEqual("123456789", result.Barcode);
            Assert.AreEqual("milk, whole milk, en:dairy-products, en:milk", result.Categories);
            Assert.AreEqual("https://example.test/api/v0/product/123456789.json", handler.RequestUri?.ToString());
        }

        [TestMethod]
        public async Task GetByBarcodeAsync_ReturnsDefaults_WhenProductIsMissing()
        {
            var handler = new RecordingHttpMessageHandler(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("{}")
            });
            var service = CreateService(handler);

            ProductInfo result = await service.GetByBarcodeAsync("000000000");

            Assert.AreEqual("000000000", result.Barcode);
            Assert.AreEqual("Unknown Product", result.Name);
            Assert.AreEqual("Unknown", result.Brand);
            Assert.AreEqual("Unknown", result.Categories);
        }

        [TestMethod]
        public async Task GetByBarcodeAsync_ReturnsDefaultsForMissingFields_WhenProductExists()
        {
            var handler = new RecordingHttpMessageHandler(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("""
                    {
                        "product": {
                            "_keywords": ["snack"]
                        }
                    }
                    """)
            });
            var service = CreateService(handler);

            ProductInfo result = await service.GetByBarcodeAsync("111111111");

            Assert.AreEqual("Unknown Product", result.Name);
            Assert.AreEqual("Unknown", result.Brand);
            Assert.AreEqual("snack", result.Categories);
        }

        [TestMethod]
        public async Task GetByBarcodeAsync_ThrowsHttpRequestException_WhenRequestFails()
        {
            var handler = new RecordingHttpMessageHandler(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.NotFound
            });
            var service = CreateService(handler);

            await Assert.ThrowsAsync<HttpRequestException>(() => service.GetByBarcodeAsync("999999999"));
        }

        [TestMethod]
        public async Task GetByBarcodeAsync_ThrowsJsonException_WhenResponseIsNotValidJson()
        {
            var handler = new RecordingHttpMessageHandler(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("not-json")
            });
            var service = CreateService(handler);

            await Assert.ThrowsAsync<System.Text.Json.JsonException>(() => service.GetByBarcodeAsync("222222222"));
        }

        [TestMethod]
        public async Task GetByBarcodeAsync_WaitsBeforeRequest_WhenRateLimitHasNotElapsed()
        {
            var handler = new RecordingHttpMessageHandler(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("{}")
            });
            var service = CreateService(handler);
            SetNextAllowedRequest(DateTimeOffset.UtcNow.AddMilliseconds(50));
            Stopwatch stopwatch = Stopwatch.StartNew();

            await service.GetByBarcodeAsync("333333333");

            stopwatch.Stop();
            Assert.IsTrue(stopwatch.Elapsed >= TimeSpan.FromMilliseconds(35));
        }

        private static OpenFoodFactsService CreateService(RecordingHttpMessageHandler handler)
        {
            ResetRateLimiter();
            var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://example.test/api/v0/product/")
            };

            return new OpenFoodFactsService(httpClient);
        }

        private static void ResetRateLimiter()
        {
            FieldInfo? nextAllowedRequest = typeof(OpenFoodFactsService).GetField(
                "_nextAllowedRequest",
                BindingFlags.Static | BindingFlags.NonPublic);

            Assert.IsNotNull(nextAllowedRequest);
            nextAllowedRequest.SetValue(null, DateTimeOffset.MinValue);
        }

        private static void SetNextAllowedRequest(DateTimeOffset value)
        {
            FieldInfo? nextAllowedRequest = typeof(OpenFoodFactsService).GetField(
                "_nextAllowedRequest",
                BindingFlags.Static | BindingFlags.NonPublic);

            Assert.IsNotNull(nextAllowedRequest);
            nextAllowedRequest.SetValue(null, value);
        }

        private sealed class RecordingHttpMessageHandler : HttpMessageHandler
        {
            private readonly HttpResponseMessage _response;

            public RecordingHttpMessageHandler(HttpResponseMessage response)
            {
                _response = response;
            }

            public Uri? RequestUri { get; private set; }

            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                RequestUri = request.RequestUri;
                return Task.FromResult(_response);
            }
        }
    }
}
