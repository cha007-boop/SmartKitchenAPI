using KitchenLib.Interfaces;
using KitchenLib.Models;
using KitchenLib.Services;
using KitchenLibTests.Fakes;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace KitchenLibTests.UnitTests
{
    [TestClass]
    public sealed class OpenFoodFactsTests
    {
        //[TestInitialize]
        //public void TestInitialize()
        //{


        //}

        [TestMethod]
        public async Task GetByBarcodeAsync_ReturnsProduct_WhenProductExists()
        {
            // Arrange
            string json = """
                {
                    "code": "123456789",
                    "errors": [],
                    "product": {
                        "_id": "123456789",
                        "_keywords": ["milk", "whole milk"],
                        "categories_tags": "Dairy products, en:Milk, milks",
                        "product_name_en": "Whole Milk",
                        "brands": "Example Brand"
                    }
                }
                """;

            var response = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json"
                )
            };

            var handler = new FakeHttpMessageHandler(response);
            var httpClient = new HttpClient(handler);

            httpClient.BaseAddress = new Uri("https://fake.fake.org/api/v0/product/");

            var openFoodFactsService = new OpenFoodFactsService(httpClient);

            var barcode = "123456789";

            // Act
            ProductInfo? result = await openFoodFactsService.GetByBarcodeAsync(barcode);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Whole Milk", result.Name);
            Assert.AreEqual("Example Brand", result.Brand);
            Assert.AreEqual("Dairy products", result.Categories);
            Assert.AreEqual(barcode, result.Barcode);
        }

        [TestMethod]
        public async Task GetByBarcodeAsync_UnrecognizedBarcode_ThrowsHttpRequestException()
        {
            // Arrange
            string json = """
                {
                    "code": "123456789",
                    "errors": [
                      {
                        "field": {
                            "id": "code",
                            "value": "0370047661163"
                        },
                        "impact": {
                            "id": "failure",
                            "lc_name": "Failure",
                            "name": "Failure"
                        },
                        "message": {
                            "id": "product_not_found",
                            "lc_name": "",
                            "name": ""
                        }
                      }
                    ]
                }
                """;

            var response = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json"
                )
            };

            var handler = new FakeHttpMessageHandler(response);
            var httpClient = new HttpClient(handler);

            var openFoodFactsService = new OpenFoodFactsService(httpClient);

            var barcode = "123456789";

            // Act
            ProductInfo? result = await openFoodFactsService.GetByBarcodeAsync(barcode);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Whole Milk", result.Name);
            Assert.AreEqual("Example Brand", result.Brand);
            Assert.AreEqual("Dairy products", result.Categories);
            Assert.AreEqual(barcode, result.Barcode);
        }

    }
}
